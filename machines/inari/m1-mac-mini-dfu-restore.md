---
title: M1 Mac mini DFU restore and macOS 26 reinstall
scope: machines/inari
machine: inari
status: active
confidence: high
created: 2026-08-23
updated: 2026-12-22
tags:
  - macos
  - apple-silicon
  - m1
  - dfu
  - apple-configurator
  - restore
---

# M1 Mac mini DFU restore 與 macOS 26 重裝

要用 Apple Configurator 從主機 Restore 目標機，必須先進入真正的 USB DFU。目標機的本機 Recovery 畫面不能當成 DFU。

主機為 M5 MacBook Air，macOS `26.5.2`，Apple Configurator `2.20`。重裝後目標機的主機與本機帳號命名為 `inari`。

## 判定 DFU：只有 `05ac:1227` 才算成功

- 目標機的啟動選項、`Options`、macOS Recovery 與「啟用 Mac」都是目標機的本機 recoveryOS。它們不等於 USB DFU，不能用來做外部 firmware restore。
- 失敗時主機曾看到 Apple USB `05ac:1901`、產品名 `Mac mini` 與 NCM transport。Configurator log 同時出現 `Unexpected backing device for booted OS proxy`，並找不到 `com.apple.RestoreRemoteServices.restoreserviced`。這是普通／recovery transport，不是 DFU。目標機先前只進到 `05ac:1901`，尚未進入 BootROM DFU。
- 成功時主機的 `ioreg` 明確顯示 `Apple Mobile Device (DFU Mode)`、Apple USB `05ac:1227`（十進位 `idProduct = 4647`）、`CPID:8103`。這才是可開始 Restore 的 gate。目標機畫面保持黑色。
- 唯讀檢查指令：

  ```sh
  ioreg -p IOUSB -l -w0 | rg 'Apple Mobile Device \(DFU Mode\)|"idProduct" = 4647'
  ```

  `0x1227`／`4647` 是成功；`0x1901`／`6401` 不是。
- 主機跳出「允許配件連接」只證明 USB data 裝置曾被偵測，不足以證明已進 DFU。Finder 或 Configurator 必須實際顯示 `Mac DFU Mode`，或由 USB `05ac:1227` 證明。
- 目標機前燈白色只表示已開機或睡眠。Firmware recovery 時可能快速閃爍或常亮琥珀色，但仍以主機看到 `05ac:1227` 為最終判定。
- Configurator 顯示 `Mac mini` 型號、開始下載 IPSW、或主機發出 USB 提示音，都不能取代 DFU gate。
- 若畫面已出現本機 Recovery，又希望使用主機已下載的 IPSW，不要在目標機選「重新安裝 macOS」重新下載。先關機，再進真正 DFU，從 Configurator Restore。

## 進入 DFU 並 Restore 的步驟

1. 主機 Mac 開機、解鎖、接電與連網。USB-C 線直接連接兩台 Mac，不經 hub/dock。線材必須支援 data 與 charging，依 Apple 文件不要使用 Thunderbolt 3 cable。
2. 面對 M1 Mac mini 機背時，目標端使用最左邊的 USB-C 埠，也就是最靠近 Ethernet 網路孔的 USB-C 埠。主機端可用任一 USB-C 埠。
3. 拔除 M1 Mac mini 其他 USB 裝置。從 Recovery／啟用畫面正常關機，確認畫面全黑後拔掉 AC 電源。
4. 先按住 M1 Mac mini 背面的 Power，再在 Power 保持按住時插回 AC。最多持續約 10 秒，但看到主機出現 DFU 或配件允許提示就立即放開，不必硬按滿 10 秒。
5. 若出現配件允許提示，放開 Power 並在主機按「允許」。不要在目標機按 Option。
6. 用上面的 `ioreg` 檢查確認真正 DFU。
7. Apple Configurator 出現 DFU 方塊後選 `Actions > Restore`。Configurator 已在主機快取約 18 GB 的 `UniversalMac_26.6.2_25G83_Restore.ipsw`，位置在：

   ```text
   ~/Library/Group Containers/K36BKF7T3D.group.com.apple.configurator/Library/Caches/Firmware/
   ```

8. Restore 完成後目標機自動重開，完成「啟用 Mac」與 macOS Setup Assistant。

Gaia NFS 掛載與 NIS 限制另見 [Inari Gaia NFS 整體 `<remote-home>` 掛載](gaia-nfs-remote-home-mount.md)。
