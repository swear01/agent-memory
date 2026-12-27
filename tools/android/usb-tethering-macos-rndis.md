---
title: 小米／HyperOS 手機用 USB 分享網路給 Mac：RNDIS 無法辨識，改用 adb forward 加 proxy
scope: tools/android
status: active
updated: 2026-12-28
tags: [android, hyperos, usb-tethering, rndis, ncm, macos, adb, proxy]
---

手機開了「USB 網路共用」，Mac 卻沒有新介面。HyperOS 2 實測（2026-07）：`adb shell dumpsys tethering` 顯示 `mUsbTetheringFunction: RNDIS`，macOS 沒有內建驅動。

## 試過而無效的路（沒有 root 時不必再試切 NCM）

- `adb shell settings put global tether_force_usb_functions 1`：回 `Permission denial: WRITE_SECURE_SETTINGS`，開了小米的「USB 偵錯（安全設定）」仍被擋。
- `adb shell svc usb setFunctions ncm,adb`：tethering 仍是 RNDIS。`getGadgetHalVersion` 回 `V2_0` 不代表可用。
- `adb shell cmd connectivity tether start`：這個子指令不存在。
- HoRNDIS 已停止維護，不要裝。
- 「Share via Ethernet」是給 USB 轉 RJ45 網卡用的，直接接 USB-C 線沒有作用。

## 可用的做法

手機關 Wi-Fi、開行動數據，裝 Every Proxy，開 HTTP 8080 與 SOCKS5 1080，然後：

```bash
adb forward tcp:18080 tcp:8080
adb forward tcp:11080 tcp:1080
curl -x http://127.0.0.1:18080 https://ifconfig.me
```

它不是系統網卡，ping、UDP 和不支援 proxy 的程式不會經過。適合 Mac 的 Wi-Fi 留在壞掉的網路上修路由器、外網走手機；連路由器管理頁時不要套 proxy。付費的 Tetrd 可能提供完整網卡，未驗證。
