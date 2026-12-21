---
title: SwairM5 闔蓋背光與耗電量測
scope: machines/swairM5
machine: SwairM5
tags: [backlight, DisplayServices, betterdisplay, battery, power, macmon, lid-close]
status: active
created: 2026-10-25
updated: 2026-12-22
---

## 闔蓋背光

- `xyz.hapi.auto-virtual-display` 已在 SwairM5 啟用內建面板的硬體亮度控制。
- 面板在線時，闔蓋會先把亮度存入 HAPI 目錄的 `lid-backlight-restore`，再用 macOS DisplayServices 調到 0。
- 開蓋後讀回並確認已恢復原值，才刪除暫存檔。這樣程序重啟後仍可恢復。
- 排查時先比對 `auto-virtual-display.log` 的闔蓋、開蓋亮度紀錄。
- 用 `betterdisplaycli get '-originalName=Color LCD' -appleBrightnessReport` 看 `Display / Nits Physical`。
- 實測時 `Display Power State` 仍顯示 3，因此要用亮度讀值判斷背光。

## 耗電量測

- 整機電池放電功率：用 `AppleSmartBattery` 的 `Voltage × InstantAmperage` 估算。
- 闔蓋 A/B/A 短測：背光為 0 時約 2.2 W；短暫調回闔蓋前保存的亮度（約 385 nits）時約 7.0 W；再調回 0 後約 2.1 W。
- 約 4.8–4.9 W 是本次亮度與背景負載下的短測差值，長時續航未量測。
- 電池遙測延遲刷新，要等新讀值再比對。
- SwairM5（M5、macOS 27）上已確認 [macmon v0.12.2](https://github.com/vladkens/macmon/releases/tag/v0.12.2) 不需管理員權限即可取樣，例如 `macmon pipe -i 3000 -s 34`。搭配 `AppleSmartBattery` 的電壓與電流量整機電池放電，用時間戳對齊，兼看中位數與尖峰。
- 電池遙測重複回傳同值時，留意其更新速度可能漏掉短尖峰。
- `chip_power` 已涵蓋 CPU、GPU、DRAM 和記憶體控制器等晶片功耗。整機功率與晶片功率的差額只記為未歸因。
