---
title: "macOS 開發機磁碟快滿：常規清理工具看不到的佔用"
scope: tools/macos
status: active
updated: 2026-12-28
tags: [macOS, disk, cleanup, var/tmp, Unity, Cursor, Homebrew]
---

# macOS 開發機磁碟快滿：常規清理工具看不到的佔用

可用空間異常低時，先看這幾處：

1. **`/private/var/tmp`**：重開機不會清。測試複本、臨時 clone 和 agent 的除錯目錄會長期留著，單次可釋放數十 GB。
2. **Agent 的工作目錄與 worktree**：批次媒體處理的中繼檔可達數百 GB（例如 `~/Documents/Codex/<date>/.../work`）；已合併的 worktree 帶著 Unity、C# 編譯快取與 log 壓縮檔。刪除前確認沒有未推送的 commit，媒體原檔另有備份或替換已完成。
3. **Cursor 快照**：`~/Library/Application Support/Cursor/snapshots` 會累積 10–20 GB 以上，可清空。
4. **影片專案輸出**：Remotion 類專案的 `out/`、`build/`、`public/clips/`。搬到雲端硬碟前先刪掉 `node_modules`，避免同步卡死。
5. **Unity 編輯器**：`/Applications/Unity/Hub/Editor/<version>` 每版約 19 GB，其中 PlaybackEngines 約 12 GB。`/Applications/Unity/Unity.app` 是 Hub 以外的獨立安裝，清舊版時一併檢查；旁邊的 `PlaybackEngines` 屬 root，要 sudo 才能刪。
6. **PrismLauncher**：instance 的 `minecraft/magic_storage_backups`、`auto_storage_backups` 會累積成數 GB 的模組自動備份。

私人細節：用 qmd.sh --private 搜尋「磁碟容量排查」
