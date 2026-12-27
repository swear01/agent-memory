---
title: 掃描巢狀封存檔：「損壞」與「可刪環境」多半是掃描器誤判
scope: tools/archives
status: active
updated: 2026-12-28
tags: [tar, gzip, zip, tarfile, backup, venv, conda, inventory]
---

# 掃描巢狀封存檔的誤判

## 「136 個損壞」其實是錯誤事件數

以 Python `tarfile`／`zipfile` 依副檔名開檔的結果，逐筆用內容重驗後，多數不是壞檔。誤判來源：

- `.tgz` 其實是 gzip 包 gzip 包 tar。`tarfile` 只解一層，報 `invalid header`；`gzip -t` 與 libarchive 都正常。
- `.zip` 其實是 shell script；`.tgz` 是 0 byte 的下載佔位檔。
- Go 測試資料的 440-byte `r.zip` 會包含自己，遞迴時被重複計數。
- 含 `[...]` 的 member 被 `bsdtar` 當成 glob，回報 `Not found in archive`。

以內容雜湊去重，把「事件數」和「不同檔案數」分開報。至少兩個獨立工具都失敗才叫損壞；無法完整驗證的原樣保留。

## 真的截斷時

- 抽出的大小等於外層 header 記的大小，表示截斷在封存前就發生。kernel log 沒有 I/O 錯誤、重讀的 SHA-256 相同，就不必再重讀硬碟。
- libarchive 說最後一個 member `needed N, only 0`，不代表救不回；GNU tar 實際取出約 76%。截斷點之前的 member 可用。

## 「476 個 venv」實際是 98 個

依目錄名 `env`、`venv` 比對，會把 Conda `pkgs/` 快取、標準庫 `venv/`、Boost／Node 的 `env/` 都算進去，也會漏掉自訂名稱。改看根目錄有沒有 `pyvenv.cfg`、`bin/activate` 加 `site-packages`、`conda-meta`。有 editable／local 依賴時，先確認它指向的原始碼已保留。

## 小檔在 exFAT 上變大

大量小檔在 exFAT 上每個至少占一個配置單元：約 75 GiB 內容占了約 108 GiB。
