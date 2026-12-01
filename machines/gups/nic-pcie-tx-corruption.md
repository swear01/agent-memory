---
title: "gups (ieda1) NIC TX corruption: PCIe completion timeout + TSO"
scope: machines/gups
machine: gups
status: active
created: 2026-12-01
updated: 2026-12-01
tags: [gups, ieda1, AQC113, atlantic, PCIe, AER, CmpltTO, TSO, ethtool, rsync, "MAC error", NFS, 資料損毀]
---

# ieda1 網卡送出資料損毀（PCIe CmpltTO＋TSO）

## 症狀

- 從 ieda1 往外送大量資料（rsync/scp 幾 GB 以上）時，SSH 報 `Corrupted MAC on input` 或 `message authentication code incorrect`。換方向傳（ieda2 → ieda1）就正常。
- 純 TCP 傳輸會靜默損毀：用 nc 傳 4GiB，sha256 不符，TCP 卻沒報錯。從 ieda1 往外的流量都會受影響，包括 NFS 讀取、HTTP、scp 給學生的檔案。
- 有時送出端會整個卡住：`ethtool -S IF` 的 `OutPackets` 停止增加，kernel 沒有 watchdog 訊息，對外看起來就是斷線。
- 兩張網卡都有這個問題：eno1（43:00.0，公網）和 enp70s0（46:00.0，10G 內網）。兩張都是 AQC113C，接在 AMD 600 晶片組下。

## 證據

- `lspci -vvv -s 43:00.0` / `46:00.0`：`UESta: CmpltTO+ UnxCmplt+`、`DevSta: CorrErr+ FatalErr+`。用 `setpci -s DEV 0x104.l=0xffffffff` 清掉後，大量送出時會立刻再出現。
- AER 是 firmware-first 模式，所以 dmesg 和 journal 都看不到這些錯誤，只能直接讀 lspci。
- ieda2（同型主機板，BIOS F12g）的兩張網卡都乾淨。ieda1 的 BIOS 是 F11。ASMedia SATA（45:00.0）乾淨。
- 損毀的樣子：在 2GiB 裡有 163 段 1448B（整個 MSS）的資料是錯的，第一段只錯一部分。這符合「網卡 DMA 讀 TX 資料時拿到錯的或遲到的 completion，再由 TSO 對錯的資料算 checksum」的推論，所以接收端驗 checksum 也會通過。

## 處置

- 暫時解法（已驗證）：在 ieda1 執行 `ethtool -K eno1 tso off; ethtool -K enp70s0 tso off`。設定後 SSH 12GB 連續三次通過（約 840 MB/s），純 TCP 12GiB 的 sha256 也一致。但 CmpltTO 仍然會發生，只是不再造成損毀，所以這不是根治。2026-12-01 是用手動設的，重開機就會失效；要不要永久設定由使用者決定，可用 NM `ethtool.feature-tso off` 或 dispatcher 腳本。
- 根治方向：到現場用 Q-Flash 把 BIOS 從 F11 更新到 F12g，更新後再看 UESta。另一個選項是測試 DevCtl2 的 Completion Timeout Disable（`setpci 0x98.w`），這要先問過使用者。
- 送出卡住時的復原方法，不用把介面關掉：`ethtool -K IF lro on; sleep 8; ethtool -K IF lro off`。atlantic driver 會在內部重啟網卡，大約 8 秒後恢復，NFS 會自動接回。
- 注意：在 ieda1 開著 TSO 做大量傳輸測試，會讓內網或公網斷線好幾分鐘（2026-12-01 enp70s0 斷了約 8 分鐘）。測試時要同時跑監看 `OutPackets` 的 watchdog。

## 影響

- 在 TSO 開著的期間，從 ieda1 讀出的資料都可能已經壞了，包括 ieda2 透過 NFS 讀 `/home`。寫入方向（ieda2 → ieda1）不受影響。
- 平常的小流量很少觸發，主要是大量連續傳輸才會出事。
- 可能和 [[recurring-hang]] 的晶片組 / POST 76 是同一個平台問題。

相關：[[recurring-hang]]、[[freeipa-ieda-servers]]
