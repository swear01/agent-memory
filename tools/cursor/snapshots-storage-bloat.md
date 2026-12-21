---
title: "Cursor snapshots 專案快照膨脹與安全清理"
scope: "tools/cursor"
status: active
updated: 2026-12-22
---

# Cursor snapshots 專案快照膨脹與安全清理

macOS 出現不明的磁碟空間吃緊時，應檢查 `<remote-home>/Library/Application Support/Cursor/snapshots`。在 Cursor 中用 Agent 或 Composer 編輯大型專案時，Cursor 會在這裡建立專案代碼樹檢查點，常累積到 15–30 GB 以上：

- `snapshots/codebases/`：存放專案完整樹狀結構。同一專案多次修改會產生多份副本。
- `snapshots/stores/`：存放內容雜湊（Content-Addressable Blobs）。

## 清理

- `snapshots/` 僅用於 Composer 歷史還原與即時比對，不包含使用者設定、擴充功能、歷史聊天記錄或驗證金鑰。
- 若不需要還原過去的 Composer 編輯點，清空 `snapshots/*` 完全安全，不會影響 Cursor 正常啟動、擴充功能運作與個人設定。
