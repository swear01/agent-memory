---
title: Codex 在 Linux 上看似主機故障的錯誤：bwrap loopback、no new privileges、quota exceeded、IPC frame
scope: tools/codex
status: active
updated: 2026-12-28
tags: [codex, sandbox, bwrap, linux, ssh, sudo]
---

以下訊息來自 Codex 的執行環境，不能拿來推論主機、SSH、DNS 或磁碟的狀態。

| 訊息 | 實際情況 | 做法 |
|---|---|---|
| `bwrap: loopback: Failed RTM_NEWADDR: Operation not permitted`，每個指令都 exit 1 | 沙箱起不來，指令沒有執行 | 換指令或重開同權限的 session 都沒用。逐指令提權（`sandbox_permissions: require_escalated`），或經使用者同意開不帶沙箱的 session。Ubuntu 24.04 arm64 曾長期如此，升到 26.04 後正常（因果未驗證） |
| `error connecting to api.github.com`、`Temporary failure in name resolution`、`Could not resolve host`、`socket: Operation not permitted` | 常是沙箱擋網路 | 同一指令提權重跑，不要改 SSH 設定 |
| `sudo: The "no new privileges" flag is set`、`/var/tmp` 為 `Read-only file system` | 沙箱限制 | 在沙箱外重查 |
| `linux-sandbox/src/linux_run_main.rs … quota exceeded (os error 122)` | `/tmp` 的使用者配額滿 | 測試暫存改到磁碟上的目錄；查法見 [tmpfs 配額](../systemd/tmpfs-quota-and-journald-disk-full.md) |
| `failed to decode code-mode IPC frame: unknown field code_mode_host_duration_ns` | 收不到任何指令結果，推測是元件版本不一致 | 不能宣稱查過主機。開新 session 重試 |

- `Bad owner or permissions on /etc/ssh/ssh_config.d/…`：沙箱把 root 的檔案顯示成 `nogroup`，不要改 `/etc`。在沙箱外執行，或 `ssh -F /dev/null`（也會略過 `~/.ssh/config` 的別名）並明確給 user、IP、`-i` 金鑰和 `-o IdentitiesOnly=yes`。
- 使用者說「你在某主機」時先跑 `whoami; hostname`，曾照話回答而說錯主機。
