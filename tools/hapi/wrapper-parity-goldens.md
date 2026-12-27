---
title: HAPI wrapper parity 快照：何時重錄、何時是競態
scope: tools/hapi/wrapper-parity-goldens
status: active
confidence: high
updated: 2026-12-28
tags: [hapi, wrapper-parity, golden, ci, bun]
---

`cli/src/parity/corpus/claude/*/golden.ts.json` 記錄 CLI 註冊的 RPC 與送到 Hub 的 agent state。新增 RPC、state 或 metadata 欄位、改 agent 啟動參數或環境變數，都會改到這些快照，即使 `bun run gen:fixtures` 顯示 `shared/fixtures` 沒有變動。

## 重錄

從 repo 根目錄用 `package.json` 指定的 Bun 版本跑 `bun run parity:record`，確認差異只有預期的欄位，再跑 `bun run test:parity`。要沿用對照組中的標準化 UUID；新增 UUID 欄位可能讓後續的 `<uuid:n>` 重新編號。

[#2623](https://github.com/tiann/hapi/pull/2623)：用 Bun 1.3.14 重錄時出現無關的子程序環境欄位差異，改用 CI 的 1.4.4 就沒有。

## `wrapper-parity` 紅了，但 PR 沒改到相關程式

先在未修改的最新 `upstream/main` 上重複跑：

- **每次都紅**：兩個各自綠燈的 PR 先後合併，快照互相沒包含對方的變動。要在最新 main 上重錄。實例 #3078 與 #1934，以 [#3153](https://github.com/tiann/hapi/pull/3153) 更新。
- **偶爾紅**（main 跑 6 次失敗 1 次，常見於 `compact`、`queue-cancel`）：測試沒等一筆寫入完成，是競態，重錄沒有用。[#3150](https://github.com/tiann/hapi/pull/3150) 已修並合併；舊分支要併入含它的 main。
- **main 都綠、自己的幾個 PR 固定紅在同樣情境**（例如 `agent-crash-respawn`、`ask-user-question`）：是自己造成的，查新加的欄位。

同樣的合併時序也會弄壞 `unit-web`：新增語言後，其他 PR 新加的介面字串在該語言缺漏就會失敗。新增介面文字時，每個語言檔（含烏克蘭語）都要補。
