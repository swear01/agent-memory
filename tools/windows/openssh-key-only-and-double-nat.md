---
title: "TP-Link Archer AX10：port forwarding 格式錯誤與 DHCP reservation imb duplication"
scope: tools/windows
status: active
updated: 2026-12-28
---

# TP-Link Archer AX10

- 原廠韌體沒有受支援的 CLI，只有 Web 與 Tether。
- forwarding 外部埠可填範圍，內部埠只收單一數值（填起始埠），否則報格式錯誤。
- DHCP reservation 出現 `imb duplication`：同一 MAC 已有舊位址的 IP&MAC binding。該頁不能編輯，刪掉那一筆再重建，重新載入後確認。
