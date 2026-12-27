---
title: Discord 通話時句柄持續增加（MMDevices 登錄機碼與 audiodg）
scope: tools/windows
status: active
updated: 2026-12-28
tags: [windows, discord, audio, handles, audiodg]
---

# Discord 通話時句柄持續增加

**症狀：** 通話中，同一個 Discord renderer 不斷開啟 MMDevices 的 Render/Properties 登錄機碼，集中在幾個音訊裝置，包括 Steam Streaming Microphone 和 Speakers 這類虛擬裝置。

**已觀察到：**

- 通話自然結束後，增長降到接近零，但已開的句柄不會立刻釋放。短期不增長之後也可能再出現。
- 關閉單一輸出裝置的全部音訊增強後，`audiodg` 的增長曾暫停。這不能證明是 Discord 或系統的根因。

根因未確認。沒有 stack 證據前，不要歸因於某個音訊驅動、Discord 的 Experimental 音訊子系統或連接埠耗盡。

**切換音訊子系統後的檢查：** 改 `settings.json` 再重啟，WebRTC log 出現 `Creating audio engine: standard` 只證明那一次有切換。之後若出現 `Deferring` 或又切回，要重讀 log。

相關：[連接埠耗盡 4231／4266](ephemeral-port-exhaustion-4231-4266.md)

私人細節：用 `qmd.sh --private` 搜尋「Discord audiodg」
