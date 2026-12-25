---
title: SwairM5 合蓋防睡眠：HAPI smart-sleep 與 Claude 活動偵測
scope: machines/swairM5
machine: SwairM5
tags: [pmset, lid-close, clamshell, hapi, claude-code, launchd, betterdisplay, lid-display-switch, backlight]
status: active
created: 2026-10-25
updated: 2026-12-26
---

用 `pmset -g` 檢查 `SleepDisabled 1`。Claude Desktop 的 keep-awake、`caffeinate` 和 Amphetamine 類 assertion 擋 idle sleep，在電池合蓋仍可能出現 `Clamshell Sleep`。BetterDisplay 與 `xyz.hapi.auto-virtual-display` 負責顯示器切換。虛擬螢幕細節見 [[virtual-display-switch-hardening]]，背光與耗電見 [[lid-backlight-and-power]]。

## 自動防休眠

- `~/Library/Application Support/HAPI/` 的 LaunchAgent `xyz.hapi.smart-sleep-watcher`（`hapi_smart_sleep.py`）每 2 秒更新 `smart-sleep.state`。
- ActivityLatch 在 busy 時開啟，idle 10 秒或 unknown 60 秒後解除。
- 常駐的 Claude 進程不能表示工作中。
- CLI、桌面 Code 與 HAPI Claude 的 transcript `~/.claude/projects/*/*.jsonl` 在 180 秒內更新，就算 busy。
- Cowork 和一般雲端聊天沒有這個訊號。
- 長時間沒有 transcript 更新時可能會睡著。電池供電並放進包包時，工作持續中要留意發熱。
- root LaunchDaemon `xyz.hapi.smart-sleep-helper`（`/Library/Application Support/HAPI/hapi-smart-sleep-helper.sh`）把超過 20 秒的 state 視為過期，退出時也會重設 `disablesleep 0`。直接手動設值可能幾秒後被校正。
- 只解除 `disablesleep` 不會讓已闔蓋的 Mac 睡著：App 的 display assertion（例如 Antigravity 的 `NoDisplaySleepAssertion`）會擋住 idle sleep。所以 helper 在闔蓋且用電池時，會在下列狀況持續約 30 秒後執行 `pmset sleepnow`：工作閒置且沒有實體外接螢幕；或電量低於 10%，此時工作中、手動倒數或外接螢幕都不例外。
- 闔蓋仍耗電時，先看 `/var/log/hapi-smart-sleep.log` 有沒有 `lid closed on battery, sleeping now (idle|low-battery)`，再用 `pmset -g log` 確認有 `Entering Sleep`。沒有就查是哪個工作讓 state 一直是 `1`。背光為 0 不代表已睡眠。
- 判斷實體外接螢幕用 `ioreg -r -c DCPAVServiceProxy -d 1` 的 `"Location" = "External"`；`HAPI Virtual Display` 不會出現在這裡。
- 改 helper 要用 `sudo install` 覆蓋 root 版本，再 `sudo launchctl kickstart -k system/xyz.hapi.smart-sleep-helper`。用 `cmp` 比對兩份檔案確認已部署。
- `/var/log/hapi-smart-sleep.log` 出現 `SleepDisabled=0` 後 2 至 10 秒又變回 `1`，但 watcher log 一直是 `blocked`：這是 heartbeat 過期，不是閒置。確認 watcher plist 的 `ProcessType` 是 `Standard`；`Background` 在高負載時會被 macOS 降速。改 plist 後要 `bootout` 再 `bootstrap`，`kickstart` 不會重讀。
- 排查時先查 state 新鮮度、launchd，以及 `/var/log/hapi-smart-sleep.log`。
- 修改 watcher 後，用 `launchctl kickstart -k gui/$(id -u)/xyz.hapi.smart-sleep-watcher` 重啟，並在同目錄用 `python3 -m unittest test_hapi_smart_sleep` 跑測試。

## 手動倒數

- 使用者說「幫我設定電腦三小時不休眠」或「用我的捷徑」時，直接執行 `~/.local/bin/keep-awake 10800`。不要開捷徑 App、不要變更工序指令權限，也不要另跑 `caffeinate`。
- 將時長換算成正整數秒數。
- 此工具與「合蓋不休眠」捷徑共用互斥鎖和心跳，已有手動倒數時會拒絕。
- 用 `pmset -g` 或 `IOPMrootDomain` 讀回：倒數中為 1/Yes，到期後為 0/No。
- 實體合蓋與 watcher 併行的情況未實測。
- 若 CLI 不可用，且確定 watcher 未載入，可用備援做法：用使用者 launchd 限時刷新既有值為 1 的過期 state。保存原 mtime，到期後還原並移除臨時工作，讓 helper 過期復原。
- 不要讓兩個 writer 共寫 state。

## 相關

Mac 重建用的來源、還原文件與測試見 [transfer_MAC PR #120](https://github.com/swear01/transfer_MAC/pull/120)。
