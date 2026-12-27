---
title: macOS 上 agent 啟動遊戲或測試，不開 Terminal 視窗也不搶焦點
scope: global/pitfalls
status: active
updated: 2026-12-28
---

- 不要用 `open X.command`：每次都讓 Terminal.app 多開一個視窗，腳本結束後還留著。用 `nohup sh X.command >/dev/null 2>&1 &`。
- 檢查：啟動前後各跑一次 `osascript -e 'tell application "Terminal" to get {id, name} of every window'`，視窗數量不應增加。
- 已經開出的視窗，用 `close (every window whose id is N) saving no` 只關自己開的那幾個。
- 不需要畫面的 Godot 測試用 `--headless`；需要原生 renderer 的測試或 render，經專案的背景啟動器執行，不要直接開窗。經啟動器轉手後的退出碼不一定可靠，以 log 判斷。
- 派 subagent 時把完整指令寫進交代，並註明禁止直接開窗。

私人細節：用 `qmd.sh --private` 搜尋「背景啟動器 Godot 測試」
