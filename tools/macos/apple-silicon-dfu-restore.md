---
title: M1 Mac mini DFU restore：`Unexpected backing device for booted OS proxy`、怎麼確認真的進了 DFU
scope: tools/macos
status: active
updated: 2026-12-28
tags: [macos, apple-silicon, dfu, apple-configurator, restore]
---

# M1 Mac mini DFU restore

已用 macOS `26.5.2`、Apple Configurator `2.20` 的 Apple Silicon 主機驗證。

## 判定 DFU：只有 `05ac:1227` 才算成功

- 失敗時主機看到 Apple USB `05ac:1901`、產品名 `Mac mini` 與 NCM transport。Configurator log 同時出現 `Unexpected backing device for booted OS proxy`，並找不到 `com.apple.RestoreRemoteServices.restoreserviced`。這是普通／recovery transport，不是 DFU。
- 成功時主機的 `ioreg` 明確顯示 `Apple Mobile Device (DFU Mode)`、Apple USB `05ac:1227`（十進位 `idProduct = 4647`）、`CPID:8103`（M1）。目標機畫面保持黑色。
- 唯讀檢查指令：

  ```sh
  ioreg -p IOUSB -l -w0 | rg 'Apple Mobile Device \(DFU Mode\)|"idProduct" = 4647'
  ```

  `0x1227`／`4647` 是成功；`0x1901`／`6401` 不是。
- 配件允許提示、Configurator 顯示 `Mac mini` 或開始下載 IPSW，都不能證明已進 DFU。

## 進入 DFU

- 面對 M1 Mac mini 機背時，目標端使用最左邊的 USB-C 埠，也就是最靠近 Ethernet 網路孔的 USB-C 埠。主機端可用任一 USB-C 埠。
- USB-C 線直連兩台 Mac，不經 hub/dock；線要支援 data 與 charging，不要用 Thunderbolt 3 線。
- 目標機先關機、拔掉 AC。按住背面的 Power，再插回 AC。最多約 10 秒，看到主機出現 DFU 或配件允許提示就立即放開，並在主機按「允許」。不要在目標機按 Option。
- 確認 `05ac:1227` 後選 `Actions > Restore`。Configurator 會把約 18 GB 的 IPSW 快取在主機：

  ```text
  ~/Library/Group Containers/K36BKF7T3D.group.com.apple.configurator/Library/Caches/Firmware/
  ```
