---
title: Mazu 長備份可重建資料清理邊界
scope: machines/mazu
machine: mazu
tags: [backup, archive, venv, conda, git, cmake, deduplication]
status: active
created: 2026-09-04
updated: 2026-12-22
---

# Mazu 長備份：封存與還原的閘門

長備份只留不可替代的內容。保留核心程式碼、Git 及必要資料，不在來源 repo 做 gc、repack 或 prune。

## 保留與排除

- 大型 log、dataset、checkpoint 和影音依使用者保留範圍處理。能生成不等於能重建，不要因此排除。
- 使用者指定 `E-Syn/sym_reg/aigfuzz/` 原樣保留，即使它在 gitignore 中，或造成小檔案瓶頸。
- 排除已辨識的 EDA 安裝包或軟體目錄時，PDK/cell library、RTL、研究工具原始碼、資料和個人腳本仍要保留，不做名稱全域排除。
- Python 環境要留 Python major/minor、平台、顯式版本清單、原 requirements/lockfile、`pyvenv.cfg`、`.egg-link` 和 `direct_url.json`。不能只留 `pip freeze`。
- Editable、VCS 或 local source 要有原始碼與 commit。
- Conda 保留 name、channel、platform、explicit specs 及本地來源依賴。
- CMake 保留 toolchain、cache 關鍵參數及精確 Git 來源。
- 先驗證 dossier 可用，再排除環境或產物。

## 外層 tar 與 canonical 結構

- Canonical 只有一棵 `home/<account>/`：現役 base 加舊版必要差異。
- 外層 tar 用 POSIX/PAX、numeric owner、xattr/ACL、sparse、verbatim NUL manifest 和 no-recursion。不要從目錄名稱推斷檔案類型。
- SQLite pathname 用 BLOB 保留非 UTF-8 bytes。
- 掃描要用 `entry.is_dir(follow_symlinks=False)` 並傳遞錯誤。`os.walk(followlinks=False)` 分類 symlink 時仍可能觸發 autofs。
- Current 檔被過濾時，仍要保留只有 overlay 封存能提供的版本。

## 私有備份的敏感資料

- 私有未加密備份要移除 credentials 和不需要的私人狀態。
- Redaction 針對實際的值。token 可藏在 Git remote、reflog 和作業 log，PEM 可藏在 JSON escapes。
- 公開 fixture 要以官方套件或 source 的 decoded SHA 驗證，不能因路徑有 test 就判定。
- 處理敏感材料時，不可發往外部服務。

## 分卷、驗證與移除

- 原生 7-Zip volume 是一個邏輯 tar.7z 的分卷。從第一卷串流即可驗證或解出，不必先合併全部卷。
- Writer 尚未完成時可能 seek 改寫前卷，不能先發布。
- 更換輸出碟時，只搬已 finalized 且 FD 未開啟的數字卷，保留第一卷和暫存檔。驗 SHA 與 fsync 後，才用 symlink 原子換入。提前建立未來卷的 symlink 會出現 `EEXIST`。
- 分卷不等同中斷續壓或容錯。
- Validator 要 drain FIFO 到 EOF，避免 tar 尾 padding 讓 `tee` 收到 `SIGPIPE`。
- 只把明確接受的 current `ENOENT` 對到精確 manifest 路徑。不能吞掉 FIFO、修改中或其他 tar 錯誤。
- 外層 inventory、CRC trailer 容量或 `7zz l` 可用於診斷，但不能證明巢狀 `cph.tgz` 或截斷卷的 payload 完整。
- 完整驗證還要做 archive test、完整解壓長度、required payload hash、完整冷讀回，以及匹配的 `COMPLETE` marker。
- 舊卷只能在覆蓋、大小、校驗、實際冷讀回與精確批次授權都成立後移除。
- 不要跑新的試產、不續寫 partial，也不清已發佈的成品來回收空間。
- 讀回、記錄、歸位與原件清除分開驗證。恢復位置與磁碟 UUID 見 [外接碟識別](external-backup-drives.md)。
