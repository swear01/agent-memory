---
title: SwairM5 合蓋防睡眠：HAPI smart-sleep 與 Claude 活動偵測
scope: machines/swairM5
machine: SwairM5
tags: [pmset, lid-close, clamshell, hapi, claude-code, launchd, betterdisplay, lid-display-switch, backlight]
status: active
created: 2026-10-25
updated: 2026-12-20
---

用 `pmset -g` 檢查 `SleepDisabled 1`。Claude Desktop 的 keep-awake、`caffeinate` 和 Amphetamine 類 assertion 擋 idle sleep，在電池合蓋仍可能出現 `Clamshell Sleep`。BetterDisplay 與 `xyz.hapi.auto-virtual-display` 負責顯示器切換。

## 自動防休眠

- `~/Library/Application Support/HAPI/` 的 LaunchAgent `xyz.hapi.smart-sleep-watcher`（`hapi_smart_sleep.py`）每 2 秒更新 `smart-sleep.state`。ActivityLatch 在 busy 開啟，idle 10 秒或 unknown 60 秒後解除。常駐 Claude 進程不能表示工作中。CLI、桌面 Code 與 HAPI Claude 的 transcript `~/.claude/projects/*/*.jsonl` 在 180 秒內更新算 busy。Cowork 和一般雲端聊天無此訊號。長時間無 transcript 更新可能睡著，電池放包包則留意工作持續時發熱。
- root LaunchDaemon `xyz.hapi.smart-sleep-helper`（`/Library/Application Support/HAPI/hapi-smart-sleep-helper.sh`）把超過 20 秒的 state 視為過期，退出亦重設 `disablesleep 0`。直接手動設值可能幾秒後被校正。先查 state 新鮮度、launchd、`/var/log/hapi-smart-sleep.log`。修改 watcher 用 `launchctl kickstart -k gui/$(id -u)/xyz.hapi.smart-sleep-watcher` 及同目錄 `python3 -m unittest test_hapi_smart_sleep`；原始備份 `backups/*.20261025`。Watcher 已實測 busy 時為 1，idle 回 0 有單元測試覆蓋。

## 手動倒數

使用者確認「幫我設定電腦三小時不休眠」或「用我的捷徑」指直接執行 `~/.local/bin/keep-awake 10800`，不用開捷徑 App、變更工序指令權限或另跑 `caffeinate`。將時長換算成正整數秒數。工具與「合蓋不休眠」捷徑共用互斥鎖和心跳，已有手動倒數會拒絕。用 `pmset -g`／`IOPMrootDomain` 讀回 1/Yes 及到期的 0/No。已驗證短倒數及兩小時倒數啟動。實體合蓋與 watcher 併行未實測。若 CLI 不可用且 watcher 確定未載入，歷史驗證用使用者 launchd 限時刷新既有值為 1 的過期 state。保存原 mtime，到期還原並移除臨時工作，讓 helper 過期復原。避免兩個 writer 共寫 state。

## 闔蓋背光

- `xyz.hapi.auto-virtual-display` 已在 SwairM5 啟用內建面板的硬體亮度控制。面板在線時，闔蓋先將亮度存入 HAPI 目錄的 `lid-backlight-restore`，再用 macOS DisplayServices 調到 0。開蓋後讀回確認恢復原值才刪除暫存檔，讓程序重啟後仍可恢復。虛擬螢幕切換有獨立的收斂檢查。
- 排查時先比對 `auto-virtual-display.log` 的闔蓋、開蓋亮度紀錄。用 `betterdisplaycli get '-originalName=Color LCD' -appleBrightnessReport` 看 `Display / Nits Physical`。2026-12-11 在電池供電下實測兩次開闔蓋，闔蓋取樣皆為 0 nits，開蓋恢復原值，虛擬螢幕正常切換。當時面板的 `Display Power State` 仍顯示 3，因此要用亮度讀值判斷背光。
- 同次闔蓋 A/B/A 短測用 `AppleSmartBattery` 的 `Voltage × InstantAmperage` 估算整機電池放電功率。背光為 0 時約 2.2 W，短暫調回當時保存的亮度（約 385 nits）時約 7.0 W，再調回 0 後約 2.1 W。電池遙測延遲刷新，要等新讀值再比對。約 4.8–4.9 W 是本次亮度與背景負載下的短測差值，長時續航未量測。
- Mac 重建用的來源、還原文件與測試見 [transfer_MAC PR #120](https://github.com/swear01/transfer_MAC/pull/120)。

## 闔蓋耗電分項

- SwairM5（M5、macOS 27）已驗證可用 [macmon v0.12.2](https://github.com/vladkens/macmon/releases/tag/v0.12.2) 免管理員權限取樣，例如 `macmon pipe -i 3000 -s 34`，同時用 `AppleSmartBattery` 的電壓與電流量整機電池放電。用時間戳對齊，兼看中位數與尖峰。電池遙測重複回傳同值時，留意其更新速度可能漏掉短尖峰。
- `chip_power` 已涵蓋 CPU、GPU、DRAM 和記憶體控制器等晶片功耗。整機功率與晶片功率的差額只記為未歸因。此機 `wiPm` 在 30 秒、11 筆樣本皆為 0.05 W，僅記感測欄位讀值，實際 Wi-Fi 功耗未獨立驗證。

## 虛擬螢幕切換加固

- 記憶體壓力、BetterDisplay 無回應和重試重疊曾伴隨 WindowServer 溢位與 `ap_panic`。
- **目前行為（`~/Library/Application Support/HAPI/lid-display-switch.swift`）**：
  - 狀態檢查優先使用原生 `CGGetOnlineDisplayList` + `NSScreen.screens`（`detectVirtualDisplayNative`）；開蓋無虛擬螢幕或合蓋已掛上虛擬螢幕時 **0 次 BetterDisplay CLI 呼叫**，僅在真正切換或鏡像／未知狀態時才回退 CLI。
  - 開蓋設回內建主螢幕改用原生 `CGConfigureDisplayOrigin(..., 0, 0)` + `CGCompleteDisplayConfiguration`（必要時先解除鏡像），不依賴 BetterDisplay。
  - CLI timeout 縮短為 5 秒；連續超時 2 次自動 `SIGTERM → SIGKILL` 並 `open -g -b pro.betterdisplay.BetterDisplay` 背景重啟（冷卻 120 秒）；連續超時達 4 次進入 300 秒熔斷退避。
  - 嚴格單一執行排程（`isReconcileRunning` + 清除 `weakWork`）：`health check` 與失敗期間的 `display reconfiguration` 不再重置退避，僅 `lid change` / `screens wake` / `session active` 會立即搶佔。
  - **外接螢幕避讓（2026-12-14）**：`detectExternalDisplayConnected` 以 `CGGetOnlineDisplayList` 扣除內建與虛擬螢幕判斷外接螢幕在線；有外接螢幕時，合蓋不掛載（若已掛載或鏡像則斷開）`HAPI Virtual Display`，開蓋亦不強制覆蓋外接主螢幕設定。
- **部署與驗證**：依 `macos-launchagent-ad-hoc-binary-deploy.md` 以新 inode 替換並執行 `launchctl bootout` + `bootstrap`。已通過 `xcrun swiftc`、`--self-test`、`codesign --verify` 與啟動零 CLI 呼叫驗證；2026-12-11 已實測兩次合蓋／開蓋，2026-12-14 已實測合蓋接外接螢幕自動斷開虛擬螢幕；BetterDisplay 實機卡死復原仍未驗證。2026-11-22 舊版備份位於 HAPI 目錄的 `backups/lid-display-switch-20261122-pre-plan-b/`。

[舊版診斷與逐次驗證](https://github.com/swear01/agent-memory/blob/f4e2dfbea776667f5b468d76c07353fb4e0977a4/machines/swairM5/hapi-smart-sleep-lid-close.md)
