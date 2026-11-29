---
title: macOS 上 agent 啟動遊戲或測試，不開 Terminal 視窗也不搶焦點
scope: global/pitfalls
status: active
updated: 2026-11-30
---

在 macOS 上，agent 若用 `open X.command` 啟動腳本，每呼叫一次，Terminal.app 就多開一個視窗，腳本結束後視窗還留著。用戶會看到一排 `X.command` 視窗。正確做法是不經 Terminal、在背景執行：`nohup sh X.command >/dev/null 2>&1 &`。啟動前先用 `osascript -e 'tell application "Terminal" to get {id, name} of every window'` 數一次視窗，啟動後再數一次，確認數量沒有增加。已經開出的視窗，用 `close (every window whose id is N) saving no` 只關自己開的那幾個。

Subagent 不用 `--headless`、直接開視窗跑 Godot 測試或 render 腳本時，每次開窗都會搶走使用者的焦點。需要原生 renderer 的測試，要經專案的背景啟動器跑，結果寫進 log 檔。以 Ascend 為例，在 worktree 根目錄執行：

```sh
sh ascend/macos/launch.sh "$PWD/ascend/game" "$(command -v godot)" --log-file <log> -s res://tests/<test>.gd; tail <log>
```

指令會等測試結束才返回。結果要看 log，退出碼不可靠。2026-11-30 實測 `score_overlap` 與 `overrun` 都在背景跑完，0 failures，也沒有搶焦點。派 subagent 時，把這條指令寫進交代，並註明禁止直接開窗跑 Godot。
