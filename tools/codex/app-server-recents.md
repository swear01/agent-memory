---
title: 第三方工具開的 Codex 對話出現在 Desktop 最近項目
scope: tools/codex
status: active
updated: 2026-12-31
---

共用 `CODEX_HOME` 時，先查新對話的 `source`，不要先搬 SQLite。Codex CLI 0.180.0 的 `codex app-server` 把來源設為 `vscode`，屬於 `thread/list` 預設會列的互動式來源。`clientInfo.name` 是客戶端識別，`threadSource` 是分析標記，都不是列表篩選的 `source`。

- 只換 `CODEX_SQLITE_HOME` 不隔離歷史。獨立的 `CODEX_HOME` 也會影響登入、設定和舊對話續接。需要 resume 時不要用 `ephemeral: true`。
- 先對實際啟動的執行檔跑 `codex app-server --help`。獨立版 `codex-app-server` 有 `--session-source`，不代表一般 CLI 的子命令也有。遇到 `error: unexpected argument '--session-source' found` 不要硬塞參數。見[上游討論](https://github.com/openai/codex/issues/23442)。
- 驗證：用測試目錄建立持久對話、完成一輪，重啟後不指定 `sourceKinds` 查 `thread/list`，再按 ID 試 `thread/resume`。另看 Desktop 最近項目，API 列表不能代替 GUI 驗收。

私人細節：私人庫搜尋「Codex 升級 最近項目」。
