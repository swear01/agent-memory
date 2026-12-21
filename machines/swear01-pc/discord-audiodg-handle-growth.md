---
title: SWear01_PC Discord 通話時 MMDevices 句柄與 audiodg 累積的對照
scope: machine
machine: swear01-pc
status: active
created: 2026-12-21
updated: 2026-12-22
tags:
  - windows
  - discord
  - audio
  - handles
  - audiodg
---

# Discord 通話時的 MMDevices 句柄累積與 audiodg 對照

症狀：同一 Discord renderer 在通話時重複累積 MMDevices Render/Properties Registry Key，集中在 Steam Streaming Mic/Speakers 和 AM310。

- 自然斷線後，同一 renderer 的增長降到接近零，但既有句柄不會立即釋放。
- 短期低增長之後仍曾再現。
- 尚無 stack 證明特定音訊驅動、Experimental 或 port 耗盡是因果。
- Audiodg 曾在既有授權下關閉單一 endpoint 的全部 enhancements 後暫停增長，但不能外推為 Discord 或系統根因。

## 目前設定與判讀

- 使用者暫停了永久固定 Standard 的做法，保留監測。
- 手動改 `settings.json` 後重啟，WebRTC `Creating audio engine: standard` 只證明當次已切換。
- renderer 的 `Deferring` 及後續切回，需要重新讀 log 才能確認。
- 官方 web bundle 的 automatic branch 是機制線索，未在桌面同版核對，不能宣稱某個開關是持久解。

## 對照方法

- 自然結束通話但保留 Discord 行程，比較至少 30 分鐘。
- 不要中斷通話，也不要同時改多個裝置。
- 只通知新的可處理異常或有效對照。
