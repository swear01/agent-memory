---
title: HAPI fork 的 carry、manifest、rehearsal 與發版陷阱
scope: projects/hapi-fork-release-carry-and-rehearsal
project: hapi
status: active
confidence: high
created: 2026-08-18
updated: 2026-12-22
tags: [hapi, fork, upstream, release, rollout]
---

# carry、manifest、rehearsal 與發版陷阱

## Carry 的重建基準

- 維護版從選定的官方 release base 出發，加上 audited queue 與維護版號的 patch 重建。
- 官方 release SHA 可以是 upstream main 的 ancestor。
- 依當版 upstream 的 packageManager 對齊發版 workflow、測試與執行環境。
- script 內若再呼叫 `bun`，要在 job 的 PATH 調整後核對實際 compiler；login shell 可能還原 PATH。
- 官方 CLI 的 `optionalDependencies` 版本屬於官方 base。

## Rehearsal 與 manifest 核對

- Rehearsal 和正式推 main 前，都要重新分頁抓 open PR、live head、review、維護者訊號與功能範圍，再核對 audit/manifest。
- 上游的新增、關閉、rebase 或合併都會改變結果。
- `OPEN_PR_AUDIT_SET_MISMATCH`：查 new、closed、stale。
- `PR_AUDIT_HEAD_STALE`：核對所有 open PR，包括 defer 的。
- 已關閉未合併的 PR 排除。已進 base 的更動記 integrated。
- 較新 head 已併入上游、但選定 base 尚無時，把有授權的 backport 記 regenerate。
- 只帶精確驗證過的 head。新 head 與舊 base 大幅衝突時可 defer。
- Carry 的 source 必須是對應的 live PR head。non-owner review finding 可觸發 `PR_QUALITY_GATE_FAILED`。
- operator 明確要求保留、又無法當 carry 的改動，記 `regenerate overlay`，audit 記 overlay 與原因。額外修補放在獨立 overlay。
- 前一版 fork commit 每一筆都要計入 manifest；舊 carry SHA 另列 drop。
- Regenerate 的 source 只能是前一版 `origin/main` 的 commit。外部 source 用 `-`，否則觸發 `MANIFEST_COMMIT_NOT_IN_ORIGIN_MAIN`。
- 發版後重做本機 rehearsal，要在隔離 clone 進行，讓它仍使用釘住的 previous main 與 manifest，避免腳本自動 fetch 後改變基準。
- 產生新 patch 時排除 `tools/maintenance/releases/`，manifest 用 `previous_release_records=inherit`。
- Rehearsal 從釘住的 `previous_origin_main` 還原舊記錄，再比對 canonical source tree。
- 把舊 patch 錄進新 patch 會一版版放大，曾達 73 MB。[Fork PR #35](https://github.com/swear01/hapi/pull/35)
- 還沒打 tag 時上游又前進：在新 pin 上 cherry-pick 舊草稿的 source commits，重建同一版號。
- cherry-pick 變空的 overlay 代表上游已收進相同修改，manifest 記 `drop upstreamed-pr-<N>`。
- 用 `git range-diff -s <舊pin>..<舊tip> <新pin>..<新tip>` 證明其餘 patch 全是 `=`。
- 選定後到發佈之間，carry 的上游 head 可能移動，refresh 會報 `CARRY_HEAD_MOVED`。
- 選定後當天就發完。若已動，只重建那一個 carry commit（`Source-PR` 行換新 head），用 range-diff 確認只有它變，重跑受影響套件，並對新 head 重新觸發 review。

## 換 base 與 patch 重放

- 換 base 時可用 `git am -3`／rerere 重放上一版適用的 patch。遇到仍有 conflict marker 或未解決檔案時先停。
- Stacked PR 取 base PR 到 child PR 的 diff。倚賴已移除 PR 的舊 patch，可從 live head 重建。
- 避免用 union merge 拼接 test blocks。
- 重跑各 carry 新增的 e2e 與全套 typecheck，補齊被其他 carry 改動的 test harness。新增 workspace 後重新 frozen install。合併 e2e 清單時保留雙方案例。
- 把 upstream PR 重放到維護版時，用 PR tree 對其 merge base 建 squash commit，再 `git cherry-pick` 到維護版 tree，可得正確的 3-way base。
- 直接 `git apply -3` PR diff 時，只要有維護版沒有的檔案，整份 patch 就會中止。
- PR 改到的上游檔案若依賴維護版尚未帶入的其他上游 PR，把該 PR 的測例拆成獨立檔，不夾帶其他 PR 的測試。
- `.xcstrings` 依 key 區塊拼接；Python `json.dumps` 無法還原 Xcode 的格式與排序。

## Hook 與 hapi-session-control

- HAPI 主 clone 的 clone-local pre-push hook 要求 HEAD 以 `upstream/main` 為基準；auto mode 也拒絕 `--no-verify`。
- 經使用者同意後，在 hook 的 `set -eu` 之後加了例外：只推 `refs/heads/release-prep/*` 時跳過檢查（原檔備份為 `pre-push.bak`）。其他分支照樣擋。
- hook 沒被追蹤，重新 clone 後要再加一次。
- 核對 `hapi-session-control` 的發行來源。安裝器 overlay 已自 maintained main 移除，技能改走 Skillshare。
- 舊 release 和 stack branch 仍有舊內容，重放時不能因此取回安裝器。
- 舊 installer 的測試曾寫進真實的 `~/.claude/skills`、`~/.codex/skills`。測試須同時隔離 `HOME` 與 `HAPI_HOME`。
- 平行 CLI suites 用不同 `TMPDIR`，避免彼此刪掉 `hapi-test-config.json` 後報 `Missing isolated hub config`。

## 發版操作

- 發版需要隔離 rehearsal、tree equality、frozen install、完整測試、operator 核准，以及 artifact digest 與 signing 核對。
- 只對 maintained fork main 使用明確帶舊 SHA 的 `--force-with-lease=main:<old-sha>`。
- Main 要先更新再推 tag，否則 release-from-main 會拒絕。
- 只推 `main`（PR head 先是它的 ancestor 即可）。同時推 PR 分支與 `main` 會讓 PR 變 merged，其 `pull_request` run 會佔用 `<workflow>-refs/heads/main` concurrency group，把 push-main 的 run 取消。
- zsh 裡 `"$NEW:refs/heads/main"` 的 `:r` 會被當成 modifier，refspec 變成 `…efs/heads/main`。一律寫 `"${NEW}:refs/heads/main"`。
- 同一 upstream pin 上的點版（後一版 = 前一版 + 一個 carry）：歷史在前一個 tag commit 上 fast-forward；manifest 的 `previous_origin_main` 填前一個 tag commit；patch queue 在 pin 上重產成線性序列，只留一個新版號 patch；舊版號 patch 記 `drop superseded-by-<tag>-rebuild`。
- Rebuild 的 release 分支不是舊 `main` 的後代，release PR 會顯示 CONFLICTING，bot 也會把整段 patch queue 當 diff 來審。
- 改開 review-only PR：`git commit-tree "<source>^{tree}" -p <舊 main> -m "Review only: ..."` 推成 `review/<tag>-delta`，diff 與 CI 只涵蓋兩版之間的差異。推 `main` 後 release PR 自動變 merged，review PR 關掉並刪分支。
- 下載 release asset 一律跑 `shasum -a 256 -c checksums.txt`。`gh release download` 曾有檔案停在 80 MiB，改用 `curl -L` 重抓才全過；mismatch 先懷疑截斷，而非 artifact 壞掉。
- 核對發布 artifact 的完整檔名：`darwin-arm64` 子字串同時命中 CLI 與 Desktop。macOS 比對 designated requirement。
- 確認 exact-main 與 tag runs 及 assets，才宣告該發布階段完成。
- `hapi-ctl.sh update all` 要在 Mac 跑（mazu 上沒有 `su_zeus`、`oracle`、Mac、swop 的 SSH alias）。從 mazu 發版時，DB 備份在 mazu 本機做，fleet rollout 交給另一台機器上的 peer session。
- `sync-from-upstream.sh` 只做 rehearsal（`--push` 會直接拒絕）。publish 歷史照 manifest 順序 `git am` 到 pin，restore 前版 records，commit「Retain…」，核對 tree 等於 `expected_source_tree` 後再加「Record…」commit，用 force-with-lease 推。

## 測試與 rehearsal 的陷阱

- 本機 `bun run test` 會停在第一個失敗的套件。改用 `test:cli`、`test:hub`、`test:web`、`test:shared`、`test:relay` 分開跑。
- `cli/src/runtime/disclaimExec.darwin.test.ts` 的 4 個測試在 HAPI agent session 內必定失敗，未修改的 checkout 也一樣；fork CI 通過。
- 本機 Bun 1.3.14 跑完整 hub suite 時，`passkey.bundle.test.ts` 兩個測試必失敗（Bun.build「Unexpected reading file」），乾淨 upstream 也一樣，單跑會過；repo 指定 Bun 1.4.4。
- 測試失敗以同主機、同負載的未修改 baseline 分類。
- 冷 dynamic import、Windows integration globalSetup hub ready、兩 CPU fixture cold render 可能讓 case timeout，甚至印出 `No test files found`。分開量 import 與實際執行；保留功能 assertions 與 continuous-streaming case。
- 跑 test 時檢查外層 `HAPI_DISABLE_PEER_TOOLS`、`HAPI_INVOKED_CWD` 洩漏；Node 內建 localStorage 會壓過 jsdom；macOS `/var` 與 `/private/var` 的路徑解析也會不同。選用各 workspace 的正式 test runner。
- Native 前階段失敗可能讓後續 iPad stage 未執行，要同時查 skipped stages。
- Hub migration 的副本 rehearsal：mazu 的 bun 較舊且沒有 workspace，直接送 `hub/src` 會 `Cannot find module '@hapi/protocol'`。在 Mac 用 `bun build --target=bun` 把開 Store 的小腳本打成單一 JS，到 mazu 對 `sqlite3.Connection.backup` 產出的副本執行，再查 `user_version`、新表與 `quick_check`。
