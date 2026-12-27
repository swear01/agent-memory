---
title: 大型 tar.7z 備份的陷阱：排除規則漏存、分卷改寫、`.partial` 假象與中止時的 busy
scope: tools/archives
status: active
updated: 2026-12-28
tags: [backup, tar, 7z, venv, conda, sqlite, exfat]
---

把整個家目錄或研究資料做成長期備份時，這些地方容易出錯。

## 選檔與掃描

- Python 環境只留 `pip freeze` 不夠，editable、VCS、local 安裝還要有原始碼與 commit（看 `.egg-link`、`direct_url.json`）。
- 不要用名稱做全域排除，會誤刪同名的個人腳本與資料。不要在來源 repo 跑 gc、repack 或 prune。
- 檔名不一定是 UTF-8，存進 SQLite 要用 BLOB。
- 用 `entry.is_dir(follow_symlinks=False)` 掃描。`os.walk(followlinks=False)` 判斷 symlink 類型時仍可能觸發 autofs。
- 憑證要依實際的值找，不能只看檔名：token 會在 Git remote、reflog、作業 log；PEM 可能藏在 JSON 跳脫字串裡。
- NFS 上數千萬個檔案的清單，用 `find -xdev` 搭配 `-prune` 直接輸出 NUL 路徑，不要用 Python 對每個節點套上百條 pattern。
- 排除規則只套在現役資料；已驗證過的舊版差異照它自己的 manifest 全數保留。被排除的現役檔案若曾讓舊版差異因「和現役相同」而省略，要從舊版補回，否則兩邊都沒有。

## 分卷

- 7-Zip 分卷是一個邏輯壓縮檔，從第一卷串流就能驗證或解開，不必先合併。
- 寫入未結束時會回頭改寫前面的卷，不能先發布。
- 中途換輸出碟：只搬已完成、沒有程序開啟的卷，留下第一卷與暫存檔；驗 SHA、fsync 後才用 symlink 原子換入。替未來的卷先建 symlink 會得到 `EEXIST`。

## 驗證與中止

- 用 FIFO 接驗證程式時要讀到 EOF，否則 tar 尾端 padding 會讓 `tee` 收到 `SIGPIPE`。
- 打包中消失的檔案只能逐一對到 manifest 才放行，不要忽略所有 tar 錯誤。
- `7zz l`、檔案清單、CRC 不能證明內層壓縮檔或截斷的卷完整。archive test、完整解壓長度、必要檔案的 hash、從目的地整份讀回都通過，才刪來源或舊備份。
- 中止時 `trap` 裡的 `mount -o remount,ro` 可能回 busy，因為 `dd`、`zstd` 還在收尾。短暫重試，再用 `findmnt` 確認是 `ro`，不要用 `|| true` 蓋掉失敗。
- tar 還沒開始就失敗時，zstd 仍會送出 13 bytes 的空 frame，留下看似存在的 `.partial`。檢查 pipeline 每一段的結果；完成標記只在全部驗證後建立，重跑前先移除舊的。
- 經 SSH 啟動的讀取程序，本機報引號錯誤時遠端可能仍在跑，重啟前先查遠端。

相關：[巢狀封存檔誤判](nested-archive-scan-false-corruption.md)、[tar --compare](tar-compare-old-backup-against-tree.md)、[抽出舊家目錄的差異](old-home-delta-extraction.md)

私人細節：用 `qmd.sh --private` 搜尋「長備份 封存」
