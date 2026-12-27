---
title: NFS 家目錄大量刪除（每秒操作數限制、先刪大檔、收尾）
scope: tools/shell
status: verified 2026-12-07
updated: 2026-12-28
tags: [NFS, rm, 儲存空間, cleanup]
---

要在 NFS 家目錄刪大量檔案（例如上萬個 run 資料夾）時照這份做。

- **估時用檔案數，不是用容量。** NFS 協定只有「刪一個檔」和「刪一個空資料夾」，沒有整個資料夾刪除；`mv` 改名不會釋放空間。伺服器端有每秒操作數限制時，多開 worker 無效，只會佔用共用工作站。
- **要先看到空間掉下來，就先刪大檔。** `find <dirs> -type f -size +1M -delete` 只花少量刪除次數就能釋放大部分空間。之後再 `rm -rf` 收掉小檔和資料夾。總時間不會變短。
- **多個 `rm -rf` 同時刪同一批資料夾，結束後會留下幾個空殼資料夾。** 收尾用 `rmdir -p <dir>/<最深的空資料夾>`，它只刪空資料夾，不會誤刪保留的資料。
- **量用量：** `quota -s` 可能卡住。用 `du -skx ~`（`-x` 避開 `thinclient_drives` 這個 Guacamole FUSE 掛載，它也絕對不能 `rm`）。資料夾太多時先抽樣：`ls -U | shuf -n 30 | xargs du -sk`。
- **要保留的 run 也能瘦身。** gate-sim 資料夾裡的 `csrc*`、`simv*`（含 `.daidir`）、`ucli.key` 是 VCS 編譯產物，佔絕大部分空間；刪掉後留下 log、執行腳本和 filelist 即可，要重跑再重新編譯。
