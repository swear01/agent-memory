---
title: "macOS：量測內建螢幕背光與整機、晶片耗電"
scope: tools/macos
status: active
updated: 2026-12-28
tags: [macOS, backlight, DisplayServices, betterdisplay, battery, macmon]
---

# macOS：量測內建螢幕背光與整機、晶片耗電

## 背光

- BetterDisplay 可讀實際亮度：`betterdisplaycli get '-originalName=Color LCD' -appleBrightnessReport`，看 `Display / Nits Physical`。`Display Power State` 在背光為 0 時仍可能顯示 3，不能用來判斷。

## 耗電

- 整機放電功率：`AppleSmartBattery` 的 `Voltage × InstantAmperage`。遙測更新很慢，等到新讀值再比較，而且可能漏掉短尖峰。
- 晶片功率：[macmon](https://github.com/vladkens/macmon) 不需管理員權限，例如 `macmon pipe -i 3000 -s 34`（M5、macOS 27 上 v0.12.2 可用）。`chip_power` 涵蓋 CPU、GPU、DRAM 和記憶體控制器；與整機功率的差額只能記為未歸因。
- 參考：M5 MacBook Air 闔蓋 A/B/A 短測，背光 0 約 2.1–2.2 W，約 385 nits 時約 7.0 W。

私人細節：用 qmd.sh --private 搜尋「闔蓋背光 耗電」
