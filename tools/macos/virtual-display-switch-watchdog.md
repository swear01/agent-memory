---
title: "合蓋自動切換虛擬螢幕：避免 BetterDisplay 卡死拖垮 WindowServer"
scope: tools/macos
status: active
updated: 2026-12-28
tags: [betterdisplay, virtual-display, WindowServer, ap_panic, CGConfigureDisplayOrigin]
---

# 合蓋自動切換虛擬螢幕：避免 BetterDisplay 卡死拖垮 WindowServer

記憶體壓力、BetterDisplay 無回應和重試重疊，曾伴隨 WindowServer 溢位與 `ap_panic`。寫自動切換程式時：

- 查狀態用原生 `CGGetOnlineDisplayList` 加 `NSScreen.screens`，只有真的要切換，或處於鏡像／未知狀態時，才呼叫 BetterDisplay CLI。
- 開蓋設回內建主螢幕用原生 `CGConfigureDisplayOrigin(..., 0, 0)` 加 `CGCompleteDisplayConfiguration`，必要時先解除鏡像。
- CLI 設 timeout（例如 5 秒）。連續超時 2 次就 `SIGTERM → SIGKILL`，再用 `open -g -b pro.betterdisplay.BetterDisplay` 重啟並設冷卻；再失敗就進入數分鐘的退避。
- 切換一次只跑一個。定期檢查和 `display reconfiguration` 不重置退避；只有開合蓋、螢幕喚醒、session 啟用能立即觸發。
- 有實體外接螢幕時不掛虛擬螢幕，開蓋時也不覆蓋外接主螢幕的設定。

替換執行檔的方法見 [launchagent ad hoc binary deploy](launchagent-ad-hoc-binary-deploy.md)。BetterDisplay 實機卡死後能否自動復原，尚未驗證。

私人細節：用 qmd.sh --private 搜尋「虛擬螢幕切換」
