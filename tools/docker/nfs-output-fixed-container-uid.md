---
title: 容器寫到 NFS 的檔案變成別的使用者，自己刪不掉
scope: tools/docker
status: active
updated: 2026-12-28
tags: [docker, nfs, uid, permission, bind-mount]
---

# 容器寫到 NFS 的檔案變成別的使用者

- **症狀：** 實驗輸出刪不掉或改不了，`ls` 顯示擁有者是一個不相干的本機帳號。
- **原因：** image 內建固定使用者（例如 `framac/frama-c` 的 `opam`，uid 1000）。
- **先排除另一種情況：** 擁有者是自己卻刪不掉，多半是上層資料夾被設成唯讀，例如刻意凍結的證據目錄。

**避免：** 輸出寫到本機的 scratch，跑完用自己的帳號複製回 NFS。`--user $(id -u):$(id -g)` 不是每個 image 都能用（上例的啟動初始化因此壞掉）；`--group-add` 能繞過 Permission denied，但輸出仍屬於 uid 1000。

**沒有 root 時把擁有者改回來**（處理過約 9400 個項目，沒有失敗）：

1. 用容器以該 uid（`--user 1000`）掛載同一目錄，把這些檔案設成自己可寫。
2. 用自己的帳號逐一複製最上層項目（保留時間戳記）、刪除原件、把複本放回原位。
3. 收回剛才開的寫入權限，再用 `find <dir> ! -user <me>` 確認沒有剩下。
