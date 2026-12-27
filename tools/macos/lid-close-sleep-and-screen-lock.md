---
title: "macOS 合蓋仍要工作：disablesleep、合蓋不睡與螢幕上鎖"
scope: tools/macos
status: active
updated: 2026-12-28
tags: [pmset, disablesleep, clamshell, lid-close, caffeinate, displaysleep, screen-lock, launchd]
---

# macOS 合蓋仍要工作：disablesleep、合蓋不睡與螢幕上鎖

## 不睡仍會上鎖

- `caffeinate` 類 assertion 只擋閒置睡眠，用電池合蓋仍會 `Clamshell Sleep`。`sudo pmset disablesleep 1` 擋住合蓋睡眠，但擋不住上鎖。`SleepDisabled 1` 時，`displaysleep` 到時仍會關螢幕，再過 `sysadminctl -screenLock status` 的延遲就上鎖。之後指令通常仍可用，檔案不一定（見下），桌面 app 自動化會回 `The computer's screen is locked`。要避免就持有 display assertion，用 `pmset -g assertions` 確認 `PreventUserIdleDisplaySleep` 為 1。這時旁人不用密碼就能使用電腦。

## 上鎖後讀不到檔案

長時間執行的 agent 曾在上鎖時連 `~/Documents` 下的專案都讀不到：`ls`、`git` 全回 `Operation not permitted`，擁有者、mode 和 flags 都正常，解鎖後就恢復（機制未確認）。

- 先查有沒有上鎖：`ioreg -n Root -d1 | grep CGSSessionScreenIsLocked`。上鎖時請使用者解鎖，不要改權限、`chflags` 或 `xattr`。
- 需要主螢幕的程式（GLFW 遊戲等）在上鎖時會找不到 monitor，`caffeinate -u` 解決不了。

## 自動切換 disablesleep

- root LaunchDaemon 讀取使用者程序寫的狀態檔，超過期限就視為過期並重設 `disablesleep 0`，自己退出時也重設。只留一個程式寫狀態；手動設值會被校正回去。
- 判斷工作中要看真正的活動，例如 Claude Code 的 `~/.claude/projects/*/*.jsonl` 最近幾分鐘有沒有更新。常駐程序存在不算。長時間沒有更新的工作可能因此睡著。
- 寫狀態的 LaunchAgent 要設 `ProcessType` 為 `Standard`。`Background` 在高負載時會被降速，狀態檔過期，看起來像 `SleepDisabled` 忽 0 忽 1。改 plist 後要 `bootout` 再 `bootstrap`，`kickstart` 不會重讀。

## 解除之後仍不睡

- 蓋子已經闔上時，只解除 `disablesleep` 不會讓它睡；別的 app 的 `NoDisplaySleepAssertion` 也會擋住。確認用電池、沒有實體外接螢幕後執行 `pmset sleepnow`。`pmset -g log` 出現 `Entering Sleep` 才算睡了，背光為 0 不算。
- 低電量時不論是否工作中都應該睡。
- 判斷實體外接螢幕：`ioreg -r -c DCPAVServiceProxy -d 1` 的 `"Location" = "External"`，虛擬螢幕不會出現在這裡。

相關：[measure backlight and power](measure-backlight-and-power.md)、[virtual display switch watchdog](virtual-display-switch-watchdog.md)

私人細節：用 qmd.sh --private 搜尋「合蓋防睡眠」
