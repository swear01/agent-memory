---
title: "gups (ieda1) NIC TX corruption: PCIe completion timeout + TX checksum offload"
scope: machines/gups
machine: gups
status: active
created: 2026-12-01
updated: 2026-12-23
tags: [gups, ieda1, AQC113, atlantic, PCIe, AER, CmpltTO, TSO, tx-checksumming, ethtool, rsync, "MAC error", NFS, 資料損毀]
---

# ieda1 網卡送出資料損毀（PCIe CmpltTO＋TX checksum offload）

## 症狀

- 從 ieda1 往外送大量資料（rsync/scp 幾 GB 以上）時，SSH 報 `Corrupted MAC on input` 或 `message authentication code incorrect`。換方向傳（ieda2 → ieda1）就正常。
- 純 TCP 傳輸會靜默損毀：用 nc 傳 4GiB，sha256 不符，TCP 卻沒報錯。從 ieda1 往外的流量都會受影響，包括 NFS 讀取、HTTP、scp 給學生的檔案。
- 有時送出端會整個卡住：`ethtool -S IF` 的 `OutPackets` 停止增加，kernel 沒有 watchdog 訊息，對外看起來就是斷線。
- 兩張網卡都有這個問題：eno1（43:00.0，公網）和 enp70s0（46:00.0，10G 內網）。兩張都是 AQC113C，接在 AMD 600 晶片組下。

## 證據

- `lspci -vvv -s 43:00.0` / `46:00.0`：`UESta: CmpltTO+ UnxCmplt+`、`DevSta: CorrErr+ FatalErr+`。用 `setpci -s DEV 0x104.l=0xffffffff` 清掉後，大量送出時會立刻再出現。
- AER 是 firmware-first 模式，所以 dmesg 和 journal 都看不到這些錯誤，只能直接讀 lspci。
- ieda2（同型主機板，BIOS F12g）的兩張網卡都乾淨。ieda1 的 BIOS 是 F11。ASMedia SATA（45:00.0）乾淨。
- 損毀的樣子：在 2GiB 裡有 163 段 1448B（整個 MSS）的資料是錯的，第一段只錯一部分。這符合「網卡 DMA 讀 TX 資料時拿到錯的或遲到的 completion，再由網卡（TSO 或 checksum offload）對錯的資料算 checksum」的推論，所以接收端驗 checksum 也會通過。

## 為什麼 offload 會讓壞資料通過

- 送出的順序是：資料放在記憶體 → 網卡透過 PCIe DMA 讀資料（ieda1 在這一步讀錯：CmpltTO 是 completion 遲到或掉了，UnxCmplt 是遲到的 completion 被拿去當成別的請求的資料）→ 網卡切封包、算 TCP checksum 和 Ethernet CRC → 送上線路。
- 開著 TSO 或 tx-checksumming 時，checksum 是網卡在讀錯之後才算的，所以壞資料會帶著「正確」的 checksum。接收端的 TCP 和 Ethernet 檢查都會通過，只有應用層有檢查的程式（SSH MAC、sha）會發現。
- 只關 TSO 只能降低機率，因為大批的 DMA 讀取變少了，但 checksum 仍然由網卡算。關掉 tx-checksumming 之後，checksum 由 CPU 在 DMA 之前就算好，讀錯的封包在接收端驗不過、被丟掉，再由 TCP 重傳補回。
- ieda2 是同型號網卡、同樣開著 offload，卻沒有 PCIe 錯誤，所以根因在 ieda1 的平台（晶片組或 BIOS F11），offload 只是讓錯誤變成靜默損毀。

## 處置

- 暫時解法（已驗證）：在 ieda1 執行 `ethtool -K eno1 tx off; ethtool -K enp70s0 tx off`，也就是關掉 tx-checksumming。這個指令會連帶關掉 TSO。改完 link 不會斷，carrier_changes 不變。
  - 只關 TSO 不夠：2026-12-01 11:25 rsync 還是遇到 MAC error。原因是網卡仍然對 DMA 讀錯的資料做 checksum offload。
  - 關掉 tx-checksumming 之後，checksum 改由 CPU 對記憶體裡正確的資料計算。被 DMA 讀錯的 frame 在接收端驗不過，會被丟掉；ieda2 `ethtool -S` 裡每個 queue 的 `InErrors` 會增加，接著由 TCP 重傳補回來。

  - 剩下的風險：TCP 16-bit checksum 理論上會讓約 1/65536 的壞 segment 漏過去。照測到的損毀率，大約幾十到上百 TB 才會漏一次。
  - 2026-12-01 使用者決定永久化：`nmcli con modify <eno1|enp70s0> ethtool.feature-tx off ethtool.feature-tso off`，寫進 `ifcfg-*` 的 `ETHTOOL_OPTS="-K IF tso off tx off"`（原檔備份 `/root/ifcfg-*.bak-20261201`）。沒有 `con up`，避免斷 NFS；下次重開後用 `ethtool -k` 確認兩項為 off。
- 根治方向：到現場用 Q-Flash 把 BIOS 從 F11 更新到 F12g，更新後再看 UESta。使用者之後自己處理 BIOS。BIOS 更新後，先清掉 UESta，再開著 offload 跑大量傳輸，確認錯誤不再出現，才用 `nmcli con modify IF ethtool.feature-tx on ethtool.feature-tso on` 改回。另一個選項是測試 DevCtl2 的 Completion Timeout Disable（`setpci 0x98.w`），這要先問過使用者。
- 送出卡住時的復原方法，不用把介面關掉：`ethtool -K IF lro on; sleep 8; ethtool -K IF lro off`。atlantic driver 會在內部重啟網卡，大約 8 秒後恢復，NFS 會自動接回。
- 關掉 tx-checksumming 後，平常的小流量下仍可能卡住送出。只有 eno1 卡住時，外面連不上 ieda1，但 ieda2 內網正常：用 `ssh -J ieda2 root@<ieda1 內網位址>` 進去，隔幾秒看兩次 `ethtool -S eno1 | grep OutPackets`，沒增加就用上面的方法，約 20 秒恢復。EDA 授權走公網，卡太久會影響執行中的作業。
- 注意：在 ieda1 開著 TSO 做大量傳輸測試，會讓內網或公網斷線好幾分鐘（2026-12-01 enp70s0 斷了約 8 分鐘）。測試時要同時跑監看 `OutPackets` 的 watchdog。

## 影響

- 在 tx-checksumming 開著的期間（不管 TSO 有沒有開），從 ieda1 讀出的資料都可能已經壞了，包括 ieda2 透過 NFS 讀 `/home`。寫入方向（ieda2 → ieda1）不受影響。
- 平常的小流量很少觸發，主要是大量連續傳輸才會出事。
- 可能和 [[recurring-hang]] 的晶片組 / POST 76 是同一個平台問題。

相關：[[recurring-hang]]、[[freeipa-ieda-servers]]
