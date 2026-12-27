---
title: 在沒有瀏覽器的 Linux 主機登入 gws（Google Workspace CLI）
scope: tools/gws
tool: gws
status: active
created: 2026-12-25
updated: 2026-12-28
tags: [gws, oauth, google, headless, ssh]
---

# 什麼時候用

遠端主機要用 `gws`，或登入失效要重登。`gws auth setup` 需要 `gcloud`，沒有就報 `gcloud CLI not found`；已有一台登入過的電腦時，沿用它的 OAuth 用戶端就好，不必再到 Google Cloud 建新的。

# 做法

在有瀏覽器、已登入 gws 的電腦上執行；使用者只負責按同意：

1. 經使用者同意，把 `~/.config/gws/client_secret.json` 用 ssh 傳到遠端同一路徑，權限 600。這是應用程式識別檔；不要複製 `credentials.enc` 或 token。
2. 遠端跑 `gws auth login --scopes <逗號分隔的完整 scope 網址>`，輸出寫到檔案，從登入網址的 `redirect_uri` 取出 port。port 每次隨機，且只聽 `127.0.0.1`。
3. 本機開 `ssh -N -o ControlMaster=no -o ControlPath=none -o ExitOnForwardFailure=yes -L <port>:127.0.0.1:<port> <host>`，再用本機瀏覽器開網址。手機或其他電腦開會卡在 localhost。
4. 確認：`gws auth status` 的帳號與 scopes，再各讀一次 `gmail users getProfile`、`drive about get`。

# 注意

- 非互動 ssh 找不到 nvm 裝的 `gws`，要自己補 `PATH`。
- 沒登入時，gws 會默默改用 gcloud 的 application default credentials，指令看似能動但帳號不對，所以要看 `auth status`。
- 主機共用家目錄時，登入一次各台都能用。解密金鑰和憑證放在同一資料夾；共用主機上 scope 只給需要的。
- 測流程可用假用戶端：設 `GOOGLE_WORKSPACE_CLI_CONFIG_DIR` 到暫存資料夾，走到 `invalid_client` 就代表網址、轉接和 callback 都通。

相關：[himalaya ortie setup](../himalaya/himalaya-ortie-setup.md)
