---
title: "清理家目錄：誤判工具已移除、搬移弄斷 symlink、丟進垃圾桶沒釋放空間"
scope: global/workflows
status: active
updated: 2026-12-28
---

# 清理家目錄

- 每次實驗不要在家目錄頂層開資料夾：改放專案目錄或 `/var/tmp/<task>/`。Agent session 從家目錄啟動時，先確認 cwd，把草稿和測試 log 放到任務的 scratch。
- 在 `~` 啟動 dc_shell、innovus、pt_shell 會留下 `command.log`、`filenames.log`、`default.svf`、`innovus.*`、`*.logv`。先 `cd` 到任務目錄再跑。
- **本機出現名為 `<host>:` 的資料夾。** 原本要傳到遠端的副本落在本機，可能是唯一一份。先和遠端比對 hash 再歸位，不能直接丟。
- 名稱怪異的空資料夾，常是腳本的參數展開錯誤留下的。
- 能從公開來源重抓的 repo 和資料集，先確認沒有本機 commit 或自己的檔案，刪除時記下網址與 commit。
- **`command -v` 找不到，不代表工具已移除。** 曾把 OpenCode 和 Bun 列為可刪，執行檔其實在 nvm 的 `node_modules/<套件>/bin/`，或被 `~/.local/bin` 的連結引用。另查 npm 全域套件、shell 啟動檔、`~/.config/systemd/user` 和腳本裡寫死的路徑。
- 共用 home 要查每一台主機的程序。用最後寫入時間判斷閒置時，排除上一輪整理、壓縮造成的變動。
- **搬移大型實驗目錄前，先數指向舊位置的絕對 symlink 和已斷的連結。** 兩份作業目錄曾有約 3.2 萬條。指向目錄內部的改成相對連結，外部的保持原樣。
- 封存後要刪原件時，先逐檔核對封存檔內的 SHA-256，並確認來源沒有新增或修改。
- `gio trash` 只是搬到 `~/.local/share/Trash`，不會釋放 NFS 家目錄的空間。

私人細節：用 `qmd.sh --private` 搜尋「家目錄 整理 偏好」。
