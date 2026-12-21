---
title: oracle 的 sudo-rs 拒絕 oracle-cloud-agent sudoers 的通配符
scope: machines/oracle
tags: [oracle, ubuntu, sudo-rs, sudoers, oracle-cloud-agent, snap]
status: active
created: 2026-11-21
updated: 2026-12-22
---

Ubuntu 26.04 的 oracle 上，每次 sudo 都印出 `wildcards are not allowed in command arguments`。原因是 sudo-rs 拒絕 oracle-cloud-agent 寫的 sudoers 通配符。實際權限沒有少，這只是警告。

- 26.04 的 `sudo` 預設是 sudo-rs（Rust 重寫）。原版 sudo 改名為 `/usr/bin/sudo.ws`，兩者由 `update-alternatives` 切換。
- oracle-cloud-agent snap 的 install/post-refresh hook 會寫 `/etc/sudoers.d/100-oracle-cloud-agent-users`，裡面有 `/bin/systemctl * unified-monitoring-agent.service` 這種參數通配符。sudo-rs 拒絕這種寫法。同一個檔案的 `WLP_SYSTEMD` 已經給了完整的 systemctl，所以權限沒有少。
- agent 升到 1.63.0-9（snap track `latest/stable/ubuntu-26.04`）後還是同樣寫法。手改檔案會在下次 refresh 被覆蓋。
- 做法：`sudo update-alternatives --set sudo /usr/bin/sudo.ws`。切換後用 `visudo -c` 檢查，應該全部 parsed OK。等 Oracle 修好後，可以用 `update-alternatives --auto sudo` 切回 sudo-rs。
- 這個 snap 的 refresh 是 `hold: forever`，要更新得手動 `sudo snap refresh oracle-cloud-agent`。
