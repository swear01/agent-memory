---
title: Windows 桌機突然重開：分辨瞬間斷電、藍屏、整機鎖死與顯卡重置
scope: tools/windows
status: active
updated: 2026-12-28
tags: [windows, event-41, kernel-power, BugcheckCode, nvlddmkm, TDR, hwinfo, librehardwaremonitor, 斷電]
---

# Windows 桌機突然重開

「突然重開」與「畫面黑掉幾秒」可能是兩個獨立問題，先分開查。先問使用者當下看到什麼：直接黑掉，或畫面和滑鼠先凍住。有一次判成「硬斷電」，其實是整機先凍住。

## 事件怎麼讀

- **Kernel-Power 41：** `BugcheckCode` 與 `PowerButtonTimestamp` 都是 0，表示沒記到藍屏或長按電源鍵。它分不出瞬間失電與鎖死後重開，也**不能**指出是電供、主機板還是 BIOS。41 是下次開機時補記的，關機多天後才出現的可能是上一次的事。
- **6008 寫的關機時間不是斷電時間**，是系統最後一次寫下的存活時間。兩次實例分別早了約 36 與 20 分鐘。要問使用者，並對照開機時間。
- 系統沒重開、只有畫面卡住或黑幾秒：查 `nvlddmkm` 事件 153，**按秒分組計數**。實例是 4 秒內 174 筆，和開機時零星 3 筆不是同一等級。關掉 PCIe ASPM 後照樣出現。

## 會誤導的地方

- 「最低處理器狀態 100%」只管時脈下限，不擋核心進入 C-state，擋不住閒置斷電。要測閒置供電的假設，用電源計畫的 `IDLEDISABLE=1`（記得還原），或 BIOS 的 `Power Supply Idle Control = Typical Current Idle`。
- 症狀符合「Ryzen 閒置斷電」不等於確診；它與電供老化在事件記錄裡長得一樣，只能一次改一項再觀察。
- 剛更新 BIOS 後才注意到的錯誤，先往前查 90 天同一事件的次數。實例在兩個月前就爆發過。
- 還會隨機斷電時先不要刷 BIOS，中途斷電可能無法開機。先改現有的供電選項，穩定後再刷；刷完設定會回預設值，事先拍下各頁。

## 記錄電壓與溫度

- 免費版 HWiNFO 忽略命令列的 `-l`、`-poll_rate`（Pro 功能）；它以管理員執行，一般權限的腳本也點不到。`nvidia-smi` 與 Core Temp 都沒有主機板電壓。
- 可行：用 LibreHardwareMonitorLib 寫小程式，每 2 秒寫一行 CSV。裝 PawnIO 並以管理員執行才讀得到主機板 Super I/O 晶片的電壓。編成 `WinExe` 沒有黑視窗，用工作排程器在登入後以最高權限啟動。
- 電壓正常仍不能排除電源：2 秒取樣看不到毫秒級跳電，最後幾筆可能沒寫進磁碟。

以上案例的根因都沒有證實。

私人細節：用 `qmd.sh --private` 搜尋「sudden power loss diagnosis」。
