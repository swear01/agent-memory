---
title: "重開機後備份沒進 NAS：用 systemd 按需掛載，掛載失敗仍留本機副本"
scope: tools/systemd
status: active
updated: 2026-12-28
---

# 重開機後備份沒進 NAS：用 systemd 按需掛載，掛載失敗仍留本機副本

為掛載點建立原生 systemd mount unit，設 `StopWhenUnneeded=yes`，備份結束後自動卸載。備份服務用 drop-in 加 `WantsMountsFor=<掛載點>`，掛載失敗時服務仍會執行並產生本機副本。NAS 同步失敗要另外回報。
