---
title: OCI 主機 SSH banner 逾時、serial console 也 Login timed out：graceful Reboot 可救回
scope: tools/oci
status: active
updated: 2026-12-28
tags: [oci, ssh, serial-console, rsa, reboot]
---

- Serial console（要用 RSA 金鑰，不收 ed25519；較新的 OpenSSH 要加 `-o HostKeyAlgorithms=+ssh-rsa`，ProxyCommand 內的 `ssh` 也要）連上了，登入仍可能 `Login timed out`，表示整台卡死，不只是 sshd 壞掉。
- 這時用 graceful Reboot，不必刪除重建；最多可能等 15 分鐘才強制關機。那次 instance 與公開 IP 都沒變。
- 恢復後看 `journalctl -b -1`。記憶體耗盡不一定有 OOM killer 紀錄，那次只有 journald 的 `Under memory pressure`。

預防見 [讓重負載服務不拖垮 SSH](../systemd/protect-ssh-from-heavy-service.md)。

私人細節：用 `qmd.sh --private` 搜尋「SSH 斷掉 救援 記憶體上限」。
