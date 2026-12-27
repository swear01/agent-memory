---
title: Godot 測試與截圖：macOS 搶焦點、新 worktree 卡住、退出時 leaked at exit、假通過
scope: tools/games
status: active
updated: 2026-12-28
tags: [godot, macos, focus, gdextension, headless, worktree, import, audio, ogg]
---

## macOS 上視窗自己搶焦點

直接跑 `godot --path <project>` 會持續搶走鍵盤焦點；`godot --path . -s script.gd` 也會開視窗；`open -g -n` 仍會閃約 1 秒。

**原因（Godot 4.7.2 原始碼）。** 顯示主視窗時，引擎先呼叫 `activateIgnoringOtherApps:YES`，再呼叫 `makeKeyAndOrderFront`。`display/window/size/no_focus` 只略過後者。macOS 14 起系統可以拒絕這個請求，所以測一次沒搶不代表沒問題。只有 `--headless` 或 `--display-driver headless` 完全不走這條路。

- 需要真實視窗時，只在暫存專案載入一個 GDExtension：啟動時把這個程序的 activation policy 設為 prohibited，視窗建好後改回 regular 並 `orderBack`，過程中不呼叫 activate。載入失敗就停止，不要退回一般啟動。subagent 也一樣。
- 只關自己開的視窗。
- 驗收：啟動後每 0.25 秒用 `osascript` 讀前景 App，約 10 秒內都不應出現遊戲程序；focused accessibility element 也應是同一個（只比身分，不讀內容）。

## 「測試通過」可能是沒跑

- 需要真實渲染的測試在 `--headless` 下可能直接跳過；`open -W` 不會傳回 Godot 的退出碼。讓測試把通過數寫進 log（`--log-file`），以 log 為準。
- 畫面改動要看截圖，且涵蓋大步數（有一關在 1000 步以後整個空白）。沒有人看過實際畫面時要寫明。

## 主 checkout 會過，新的 worktree 卡在某個腳本或失敗

先跑一次 `godot --headless --path <專案> --import` 再測，派 agent 時也寫進交代。匯入可能另外產生無關的 `.uid` 檔，commit 前挑掉。

## 音訊

- **加了背景音樂後出現 `leaked at exit`／`resources still in use`。** 音訊伺服器在 stop 之後的幾次引擎更新才釋放 playback。`--quit` 預檢也會觸發。有效做法：只有遊戲是執行中的主場景時才播音樂，並在啟動約 1 秒後開始；退出與關閉視窗時先停音樂、等 0.2 秒再 quit；音樂開關用暫停，不用 stop／play。驗證時也要在音樂播放中退出一次。
- **ffmpeg 轉 OGG 報 `Unknown encoder 'libvorbis'`。** 改用 `vorbis-tools` 的 `oggenc`。

不開 Terminal 視窗的啟動方式見 [macOS 背景啟動](../../global/pitfalls/macos-agent-launches-without-terminal-or-focus.md)；activation policy 造成的圖示問題見 [Dock 圖示](godot-macos-dock-icon.md)。

私人細節：私人庫 `profile/game-and-frontend-preferences.md`
