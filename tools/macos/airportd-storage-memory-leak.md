---
title: "macOS 記憶體壓力警告，但程序列表沒有大戶：airportd 與儲存空間頁面"
scope: tools/macos
status: active
updated: 2026-12-28
---

# macOS 記憶體壓力警告，但程序列表沒有大戶：airportd 與儲存空間頁面

症狀：`sysctl kern.memorystatus_vm_pressure_level` 為 2（警告），`ps` 卻看不到吃記憶體的程序。常見於長時間開機的 Mac。

- **找真正的用量：** 用 `top -l 1 -o mem -stats pid,command,mem,cmprs`（含壓縮記憶體），再用 `sudo heap -s <pid>` 看堆了什麼。`leaks` 會回報 0，因為物件仍被引用。
- **airportd（macOS 26.6.2）：** Wi-Fi 開著時約每 5 秒留下一組 `dispatch_mach_msg_t`＋`xpc_serializer_t`，可累積到數 GB。關 Wi-Fi 後立即停止。根因未查明；27.x 是否修好未證實。
- **Storage.appex：** 「系統設定 → 儲存空間」一直開著時，會累積 `DADisk` 並持續吃 CPU。用完關掉「系統設定」。

處理，不必重開機：

1. 只用有線網路的機器可關 Wi-Fi：先用 `route -n get default` 確認預設網路走有線，再執行 `networksetup -setairportpower <Wi-Fi 介面> off`。
2. 關閉「系統設定」，再 `sudo kill` airportd；launchd 會自動拉起。

確認：壓力等級回到 1；隔 30 秒跑兩次 `sudo heap -s $(pgrep -x airportd) | grep dispatch_mach_msg_t`，數字不再增加。

## 大版本升級會清掉 launchctl disable

macOS 26→27 升級後，先前 `launchctl disable` 的使用者服務又啟用。要長期停用，可用 LaunchDaemon 在開機時重新停用。關閉的 Wi-Fi 等設定也要在升級後重查。

私人細節：用 `qmd.sh --private` 搜尋「airportd」。
