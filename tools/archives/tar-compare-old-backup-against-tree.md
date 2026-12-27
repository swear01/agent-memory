---
title: 用 GNU tar --compare 判斷舊備份能不能刪：讀報告與萃取差異的陷阱
scope: tools/archives
status: active
updated: 2026-12-28
tags: [tar, compare, gzip, rsync, hardlink, dedup, backup]
---

# 用 tar --compare 判斷舊備份能不能刪

## 讀報告

- 內容差異的字樣是 `Contents differ`，沒有 s；寫成 `Contents differs` 曾漏掉大小相同但內容不同的檔案。`Size differs`、`Cannot stat`、symlink／型態不同也要列入。
- exit code 不夠用：只差 mtime 也回 1，缺少路徑回 2，都不是封存檔損壞。
- 目的地是 exFAT 時，UID、GID、mode、mtime 幾乎全部不同，先濾掉再數。
- 每一代備份分開判定，都要讀到檔尾：差異可能集中在最後幾 GB。
- 找 gzip 錯誤只比對行首的 `gzip:`；合法路徑 `.../go/compress/gzip: Mod time differs` 會誤報。有疑問就單獨跑 `gzip -t`。
- 給檔案清單時只列檔案。同時列父目錄和子檔，會重複選取而出現假的 `Not found`。

## 只萃取差異檔時

- 相對 symlink 的目標若和現役相同，不會出現在差異清單，抽出後變成 dangling，要從現役目錄補入。絕對 symlink 逐一看指向哪裡。
- `hardlink --content` 會忽略 mode、owner、時間，可能把權限不同的檔案併成同一個 inode。用保留 metadata 的預設比對，並排除 `.git/`。
- `rsync --out-format` 裡的 `\t` 會照字面輸出，要在 shell 傳入真正的 tab（`$'...\t...'`）。

選檔原則見 [抽出舊家目錄的差異](old-home-delta-extraction.md)。
