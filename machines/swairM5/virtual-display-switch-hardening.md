---
title: SwairM5 虛擬螢幕切換（lid-display-switch）加固與 BetterDisplay 超時處理
scope: machines/swairM5
machine: SwairM5
tags: [lid-display-switch, betterdisplay, virtual-display, WindowServer, ap_panic, CGConfigureDisplayOrigin]
status: active
created: 2026-10-25
updated: 2026-12-22
---

症狀：記憶體壓力、BetterDisplay 無回應和重試重疊曾伴隨 WindowServer 溢位與 `ap_panic`。

虛擬螢幕切換有獨立的收斂檢查。

## 目前行為（`~/Library/Application Support/HAPI/lid-display-switch.swift`）

- 狀態檢查優先用原生 `CGGetOnlineDisplayList` + `NSScreen.screens`（`detectVirtualDisplayNative`）。開蓋時沒有虛擬螢幕，或合蓋時虛擬螢幕已掛上，都是 0 次 BetterDisplay CLI 呼叫。只有真的要切換，或處於鏡像／未知狀態時，才回退到 CLI。
- 開蓋設回內建主螢幕時，改用原生 `CGConfigureDisplayOrigin(..., 0, 0)` + `CGCompleteDisplayConfiguration`（必要時先解除鏡像），不依賴 BetterDisplay。
- CLI timeout 為 5 秒。
- 連續超時 2 次：自動 `SIGTERM → SIGKILL`，再用 `open -g -b pro.betterdisplay.BetterDisplay` 背景重啟（冷卻 120 秒）。
- 連續超時達 4 次：進入 300 秒熔斷退避。
- 嚴格單一執行排程（`isReconcileRunning` + 清除 `weakWork`）：`health check` 與失敗期間的 `display reconfiguration` 不會重置退避。只有 `lid change`／`screens wake`／`session active` 會立即搶佔。
- 外接螢幕避讓：`detectExternalDisplayConnected` 用 `CGGetOnlineDisplayList` 扣除內建與虛擬螢幕後，判斷外接螢幕是否在線。有外接螢幕時，合蓋不掛載 `HAPI Virtual Display`；若已掛載或正在鏡像，則斷開它。開蓋時也不強制覆蓋外接主螢幕的設定。

## 部署與驗證

- 依 `macos-launchagent-ad-hoc-binary-deploy.md` 以新 inode 替換，並執行 `launchctl bootout` + `bootstrap`。
- 部署後的檢查：`xcrun swiftc` 編譯、`--self-test`、`codesign --verify`，並確認啟動時零 CLI 呼叫。
- BetterDisplay 實機卡死後的復原尚未驗證。
