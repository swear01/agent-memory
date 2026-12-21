---
title: DVLab monitoring dashboard deploy and PR review
scope: projects/dvlab-mis
status: active
updated: 2026-12-22
---

- **合併後要部署 Dashboard。** `DVLab-NTU/dvlab-dashboard` 合併後直接部署並讀回，不必再問使用者。以 checkout owner 執行 `ssh su_zeus 'cd /opt/dvlab-dashboard && git pull --ff-only'`，再核對 Zeus LAN/VPN URL `http://192.168.1.201/`。
- **`dubious ownership`。** 一般 SSH 帳號遇到此錯誤時，不要用全域 `safe.directory` 跳過，否則檔案可能留下錯 owner。
- 靜態檔案立即生效。改 `config.env` 或 NGINX template 時，才需要處理服務設定。
- **Review 與 CI。** 先查 repo 現行的 review 與 CI。Codex `@codex review` 回傳的 review commit 收據，必須和最新 head 一致。此 repo 的 `/swear-review` 曾兩次都無回應，改用 `` `@codex review` ``，並等 `codex-review-state` 的 status 變成 completed。
- **NGINX 安全更新。** 以 Ubuntu 套件版號核對公告。`nginx -v` 只顯示 upstream 版號。核對 master/workers 的執行檔、`nginx -t`、`dpkg --audit`、Dashboard HTTP/HTTPS 與 JSON，以及同機 Valkyrie gateway 的 HTTPS。
- **Linux agent 重裝。** 執行 `ssh su_zeus 'cat /opt/dvlab-dashboard/deploy-glances-agent.sh' | ssh su_<host> 'sudo bash'`。utux 用 `ssh utux`，inari 用 `ssh inari`。Mac 走 macOS 腳本，並用 `launchctl kickstart -k system/tw.dvlab.glances` 重啟。兩者帳號皆 sudo NOPASSWD。
- **Glances 版本統一。** 部署腳本的 `pip install` 不會升級既有 venv。要統一版本時，執行 `sudo /opt/glances-venv/bin/pip install --upgrade 'glances[web]'` 再重啟。七台主機曾統一為 4.5.9。
- **本機預覽。** 從 production 取 `usage.json`、`detail.json`、`localusage.json`、`overview.json`，放進 gitignored 的 `web/`，在該處執行 `python3 -m http.server`。
- **Storage 排版。** 用 CSS subgrid 對齊每台第 N 顆磁碟：`grid-row: span 1+maxDisks`、`grid-template-rows: subgrid`，間距放 padding 以收合空 track。Overview 與 Storage 共用 `web/common.js` 的 `nfsTiles()`。
- **Per-owner bar 溢出。** 原因是 `min-width`，多 owner 時 bar 會溢出。
- Glances 數值與收集的陷阱見 [glances-metrics-accuracy.md](glances-metrics-accuracy.md)；GPU 監控見 [gpu-metrics-pitfalls.md](gpu-metrics-pitfalls.md)。
