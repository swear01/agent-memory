---
title: HAPI 的自動測試要隔離：獨立 TMPDIR、HAPI_HOME，並移除正式 hub 的變數
scope: tools/hapi
status: active
updated: 2026-12-28
tags: [hapi, testing, vitest, playwright, worktree, TMPDIR, HAPI_HOME, CLI_API_TOKEN, detached]
---

# HAPI 的自動測試要隔離

```bash
t=$(mktemp -d /var/tmp/hapi-test.XXXXXX); h=$(mktemp -d /var/tmp/hapi-home.XXXXXX)
env -u HAPI_API_URL -u CLI_API_TOKEN -u HAPI_CLI_EXECUTABLE \
  TMPDIR="$t" HAPI_HOME="$h" bun run test
```

每次執行都用新的目錄，包含同一 worktree 裡的 focused 與 full suite。手動測試環境見 [在正式 runner 旁邊測試](test-beside-live-runner.md)。

## 沒隔離時的症狀

- **`Missing isolated hub config`，或大量 suite 在 setup 就失敗，說 `/tmp/hapi-test-config.json` 不存在。** 兩套測試共用這個檔，一個的 teardown 會刪掉另一個的。換獨立 `TMPDIR` 重跑。
- **Hub 上冒出沒人開的 `/tmp` session**（CLI 版本是某個 clone 的版本）。`runner.integration.test.ts` 繼承了正式環境的 token 與 `HAPI_API_URL`。看該機 runner log 的 `Spawning session { directory: "/tmp" … }`，從 Hub 封存，不要直接 `kill -9`。[#1521](https://github.com/tiann/hapi/pull/1521) 把 integration 移出預設測試，舊分支仍可能踩到。
- `spawnHappyCLI.test.ts` 失敗：漏掉 `-u HAPI_CLI_EXECUTABLE`。
- 沒有 `CLI_API_TOKEN` 時 integration 會整組略過，回報時要說明。真的要跑就給它專用的 hub、token 和 `HAPI_HOME`。
- **Playwright 等不到元素，或 `/e2e-fixtures/<新 fixture>.html` 拿到登入頁。** Port 5179 上是別的 worktree 的 dev server，`reuseExistingServer` 直接連了過去。先查 5179，或用 `PLAYWRIGHT_WEB_PORT=5287 npx playwright test e2e/<spec>`。

## 看起來像別的問題

- 只有 hub 或 cli 的 typecheck 說缺新欄位：worktree 的 `node_modules` 可能經 symlink 讀到主 checkout 的舊 shared。先查 workspace package 的真實路徑，再改型別。
- 本機 Bun 要和 repo 的 `packageManager` 同版。用 1.3.14 跑要求 1.4.4 的 repo，hub 的 passkey 打包兩個測試和 shared 的 `peerDisplayTitle` 會穩定失敗。「基底也失敗」只證明不是這次改壞的。

## 跑哪些、怎麼判定

- `bun run test` 是 `test:cli && test:hub && test:web && test:shared`，前面一失敗，後面都不執行。CLI 有既有失敗時，另外跑其餘三個；曾有改 DB schema 的 PR 因此漏掉 10 個 hub migration 失敗。
- 根目錄的 `bun run test -- <檔案>` 不會轉傳檔名，會跑整套。進到 workspace：`cli`、`web` 用 `bunx vitest run src/...`，`hub` 用 `bun test <檔案>`。
- `runner.integration.test.ts` 的 stress test 會同時開 20 個真實 CLI，小主機忙碌時失敗數每次不同。要說和改動無關，先在同樣負載下用乾淨的 base 重跑。

## 留下的程序

- 中斷的測試會留下真實的 agent 程序（曾有 106 個，load 到 124）。只收 `HAPI_HOME` 在測試目錄底下的程序，並對照 `runner.state.json`，不要動正式 session。
- 寫會啟動 detached session 的測試時：記下自己開的 PID 或 process group，確認都退出後才刪暫存目錄。Runner 要走自己的 `stopRunner`；先被 tree-kill 殺掉，下一個測試會讀到舊 PID。
