---
title: ADFP 家目錄大量刪除（NFS 刪除上限、先刪大檔、收尾）
scope: projects/ntu-cvsd-adfp
status: verified 2026-12-07（3.8 TiB → 0.43 GiB）
updated: 2026-12-07
tags: [ADFP, NFS, rm, 儲存空間, Guacamole, cleanup]
---

要在 ADFP 家目錄刪大量檔案（例如 HW3 掃描留下的上萬個 run 資料夾）時照這份做。

- **估時用檔案數，不是用容量。** `/share1` 是 NFS 4.2（soft mount）。協定只有「刪一個檔」和「刪一個空資料夾」，沒有整個資料夾刪除；`mv` 改名不會釋放空間。伺服器端每秒約處理 1,000–1,200 個刪除，所有 VM 共用這個上限。實測 worker 從 12 加到 32、再多開一台 VM 加 20 個 worker，速度都不變。所以開 4 個 worker 就夠，預估時間 = 檔案總數 ÷ 1,000 秒。多開只會佔用共用工作站。
- **要先看到空間掉下來，就先刪大檔。** `find <dirs> -type f -size +1M -delete` 在 HW3 gate-sim run 資料夾（911 個檔，其中 80 個大於 1 MB）用約 9% 的刪除次數釋放約 80% 的空間。之後再 `rm -rf` 收掉小檔和資料夾。總時間不會變短。
- **多個 `rm -rf` 同時刪同一批資料夾，結束後會留下幾個空殼資料夾**（只剩空的 `03_GATE` 之類）。收尾用 `rmdir -p <dir>/<最深的空資料夾>`，它只刪空資料夾，不會誤刪保留的資料。
- **用按鍵送破壞性指令前先核對。** 用 heredoc 寫成腳本，在 ADFP 上 `md5sum`，和本機 `md5 -q` 比對一致才用 `nohup setsid nice bash script > log 2>&1 &` 執行。腳本最後 `echo done $(date +%T)`，之後用 `grep '^done' log` 判斷是否跑完（錯誤訊息裡會出現 `.normal_done`，不加 `^` 會誤判）。工作跑在背景，登出 Guacamole 也不會停。
- **量用量：** `quota -s` 會卡住。用 `du -skx ~`（`-x` 避開 `thinclient_drives` 這個 FUSE 掛載，它也絕對不能 `rm`）。資料夾太多時先抽樣：`ls -U | shuf -n 30 | xargs du -sk`。
- **Guacamole 重連後先截圖再打字。** 每次登入可能分到不同 VM，桌面上沒有先前的終端機。client 狀態是 WAITING 時不要再跑 `adfp-vpn login`，會出現「超出连接数量」；先用 `authenticationService.logout()` 登出再登入。
- **滑鼠能用但終端機完全不吃按鍵**（連 Enter 都沒反應）時，直接再開一個新的終端機視窗，在新視窗打字。2026-12-07 遇到一次；使用者猜測和 Mac 輸入法切到注音有關，未驗證。
- VPN 可能中途自己斷，分頁會變成 Chromium 錯誤頁。`adfp-vpn status` 確認後 `adfp-vpn up`、`adfp-vpn login` 重來；先前的背景工作不受影響。

- **要保留的 run 也能瘦身。** `03_GATE` 裡的 `csrc*`、`simv*`（含 `.daidir`）、`ucli.key` 是 VCS 編譯產物，佔該資料夾 99% 以上；刪掉後留下 `g_tb*.log`、`03_run`、`rtl_03.f` 即可，要重跑再重新編譯。

預防：之後跑大量合成/模擬掃描時，結果收回來就把該 run 的 `03_GATE` 和失敗的 run 刪掉，不要整批留著。
