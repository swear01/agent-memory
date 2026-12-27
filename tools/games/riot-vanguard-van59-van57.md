---
title: Riot Vanguard VAN 59／VAN 57：服務註冊遺失與開機載入
scope: tools/games
status: active
updated: 2026-12-28
tags: [windows, riot-vanguard, league-of-legends, van-59, van-57]
---

# Riot Vanguard VAN 59／VAN 57

環境：Windows 11 build 26200、League of Legends 16.17、Vanguard 1.19.0.6。

## 症狀

- **VAN 59：** League Client 顯示 `VGC connect: Failed to connect to Vanguard client`、status `-81`、exit code `59`。
- **VAN 57：** `vgc` 以 exit code `57` 結束，Riot Client 收到 `PLAYER_LACKS_VANGUARD_SESSION`，玩家被移出列隊。

## 判斷

- `sc queryex vgc` 的 `WIN32_EXIT_CODE 1` 和事件 7023 的 `Incorrect function` 只是表層訊息，要看 `SERVICE_EXIT_CODE`。
- `sc query vgk` 查不到服務，但 `vgk.sys` 還在、簽章有效：驅動的服務註冊遺失了。
- 沒啟用 Pre-Check 時，依 Riot 文件 `vgc` 應為 Automatic。若是 `DEMAND_START`，也是安裝不完整的跡象。
- Vanguard 自己的 `.log` 是受保護的二進位檔，只有 Riot 能解讀。

## 修復

1. 用官方解除安裝程式移除 Vanguard，重開機，再由 Riot Client 重裝。之後 `vgk` 應為 `SYSTEM_START`，`vgc` 應為 `AUTO_START`。
2. 重裝後再完整重開機一次。只手動啟動 `vgk` 和 `vgc` 不夠：可能短暫顯示 `VGC connect+login OK`，接著以 57 結束。
3. 仍失敗時，把 `C:\Windows\vgkbootstatus.dat` 改名備份，確認 `vgc` 為 Automatic，再完整重開機，讓它重建。

不要只把 `vgc` 改成 Automatic，這補不回遺失的 `vgk`。也不要自己猜參數建立 `vgk` 服務或登錄值。

## 檢查

League Client 依序出現 `VGC connect`、`VGC login`、`VGC connect+login OK`、`Successfully logged in to Vanguard client`。監看一分鐘以上，沒有 7023 或 57，`vgk` 和 `vgc` 都維持 Running。

同時可排除：Driver Verifier、BCD 的 `testsigning`／`nointegritychecks`／`flightsigning`、Winsock 裡的 Bonjour `mdnsNSP.dll`、Defender 和 Code Integrity 的封鎖事件。

私人細節：用 `qmd.sh --private` 搜尋「Vanguard VAN 59」
