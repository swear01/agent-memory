---
title: "Ubuntu 26.04 的 sudo-rs：wildcards are not allowed in command arguments"
scope: tools/shell
status: active
updated: 2026-12-28
tags: [ubuntu, sudo-rs, sudoers, oracle-cloud-agent, snap]
---

# Ubuntu 26.04 的 sudo-rs：wildcards are not allowed in command arguments

症狀：每次 sudo 都印出 `wildcards are not allowed in command arguments`。Oracle Cloud 的 Ubuntu 主機上，來源是 oracle-cloud-agent。

- oracle-cloud-agent snap 的 install/post-refresh hook 會寫 `/etc/sudoers.d/100-oracle-cloud-agent-users`，內有 `/bin/systemctl * unified-monitoring-agent.service`。1.63.0-9 仍是這種寫法，手改檔案會在下次 refresh 被覆蓋。
- 同檔的 `WLP_SYSTEMD` 已給完整的 systemctl，所以權限沒有少，這只是警告。其他來源的 sudoers 要自己核對。

不想看到警告：`sudo update-alternatives --set sudo /usr/bin/sudo.ws`，再用 `visudo -c` 確認全部 parsed OK。上游修好後用 `update-alternatives --auto sudo` 切回。

私人細節：用 qmd.sh --private 搜尋「Ubuntu 26.04 升級 救援路徑」
