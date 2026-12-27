---
title: 輪替 HAPI Hub 的 CLI_API_TOKEN
scope: tools/hapi
status: active
updated: 2026-12-28
tags: [hapi, hub, token, rotation, runner]
---

Hub 同時只接受一組 `CLI_API_TOKEN`，執行中的 session 也不會改用新值（v0.36.7 時）。輪替必然中斷 session，沒有新舊並存的過渡期，要先排維護時段。

- **切換前再讀一次每個存放 token 的檔案**，包含同一台上的額外 runner 和舊的 Hub 啟動入口。發生過其他程式把舊值寫回去。
- 切換前記下每個 session 的原生對話 ID、主機和工作目錄，之後依此恢復；不要重送中斷前的工具指令。
- 驗收：新 token 得 200、舊 token 得 401；每台 runner 在線，主 PID 等於 `runner.state.json` 的 PID。
- 漏改的機器上，`hapi ping-peer`／`inspect-peer` 會回 `failed to exchange access token for JWT (Invalid access token)`。
- 網頁登入也要換新值，記得告訴使用者去哪裡拿。
- 離線主機要等上線才能補改；若回退到舊值，外洩的那份也重新有效。
- 查設定時只取需要的鍵並遮罩：`~/.hapi/settings.json` 還有 `vapidKeys.privateKey`。

私人細節：用 `qmd.sh --private` 搜尋「HAPI token 輪替紀錄」。
