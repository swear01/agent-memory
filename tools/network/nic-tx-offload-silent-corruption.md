---
title: "網卡送出的資料靜默損毀：PCIe completion timeout 加 TX checksum offload"
scope: tools/network
status: active
updated: 2027-01-01
tags: [AQC113, atlantic, PCIe, AER, CmpltTO, TSO, tx-checksumming, ethtool, rsync, NFS]
---

# 網卡送出的資料靜默損毀：PCIe completion timeout 加 TX checksum offload

實例：AQC113C（atlantic driver）接在 AMD 600 系列晶片組下，Rocky 8。

## 症狀

- 往外送幾 GB 以上時，SSH/rsync 報 `Corrupted MAC on input` 或 `message authentication code incorrect`；反方向正常。
- 純 TCP 會靜默損毀：用 nc 傳 4 GiB，sha256 不符，TCP 沒報錯。NFS 讀取、HTTP 等所有往外的流量都受影響。
- 有時送出端整個卡住：`ethtool -S IF` 的 `OutPackets` 停止增加，kernel 沒有 watchdog 訊息，看起來就是斷線。此時 link 仍是 up、`InPackets` 照常增加，ping 閘道不通、neighbor 是 `INCOMPLETE`；主控台和其他網卡正常，所以不要當成當機去重開。

## 判斷

- `lspci -vvv -s <dev>` 出現 `UESta: CmpltTO+ UnxCmplt+`、`DevSta: CorrErr+ FatalErr+`。用 `setpci -s <dev> 0x104.l=0xffffffff` 清掉，大量送出後又出現。
- AER 若是 firmware-first，dmesg 和 journal 都看不到，只能直接讀 lspci。
- 損毀以整個 MSS（1448 B）為單位。

## 處置

- 只關 TSO 不夠：checksum 仍由網卡在 DMA 讀錯之後才算，實測 rsync 還是遇到 MAC error。
- 執行 `ethtool -K IF tx off`（連帶關掉 TSO），link 不會斷。checksum 改由 CPU 在 DMA 前算好，讀錯的封包會在接收端被丟掉並重傳，接收端 `ethtool -S` 的 `InErrors` 會增加。16-bit checksum 理論上仍可能漏掉約 1/65536 的壞 segment。
- 永久化：`nmcli con modify <con> ethtool.feature-tx off ethtool.feature-tso off`，下次啟用連線後用 `ethtool -k` 確認。
- 送出卡住時不必關介面：`ethtool -K IF lro on; sleep 8; ethtool -K IF lro off`，atlantic driver 會在內部重啟網卡。關掉 tx offload 後仍可能偶爾卡住。
- 切換前重查：有送出需求時隔幾秒比對兩次 `OutPackets`，若已恢復就不切換。重看 D 狀態 kworker 的 `/proc/<pid>/stack`；若卡在網卡驅動、rtnl 鎖或無法判讀，先停手。程序存活時間不是阻塞時間。
- 恢復後確認送出計數持續增加、從另一台機器連到服務、原有管理連線與必要的對外服務正常，並核對 offload 設定。閘道不回 ping 不代表外網仍斷，勿只因這點重複切換。
- 比較同型機前先核對維修史。若對照機換過主機板且 BIOS 版本也不同，不能把沒有 PCIe 錯誤歸功於新版 BIOS。
- 若懷疑換板，可比對安裝日誌（如 `/var/log/anaconda/syslog`）的 DMI 和 `read permanent MAC address` 與目前的 BIOS 版本、`ethtool -P IF`。多個板載網卡的永久位址都不同是線索，仍須排除移機，並用維修紀錄或主機板序號確認。
- 驗證 BIOS 更新效果時，先保持 TX checksum offload 和 TSO 關閉，比較更新前後是否新增 PCIe 錯誤、跨機檔案雜湊是否相符，以及低流量時送出是否再卡。BIOS 更新能否根治尚未驗證。
- 開著 TSO 做壓力測試可能讓該網路斷線數分鐘，測試時同時監看 `OutPackets`，並保留另一條連線。
- offload 開著的期間，從這台讀出去的大檔都可能已損毀，要用來源端的雜湊重新比對。寫入方向不受影響。

相關：[linux silent hang netconsole](../observability/linux-silent-hang-netconsole.md)

私人細節：用 qmd.sh --private 搜尋「網卡 TX offload」
