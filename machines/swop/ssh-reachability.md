---
title: "swop SSH goes over Tailscale"
scope: machines/swop
machine: swop
status: active
confidence: high
created: 2026-11-17
updated: 2026-12-26
tags:
  - ssh
  - tailscale
  - windows
  - cursor-agent
---

# 連線路徑

- `ssh swop` 走 Tailscale（主機名 `swear01-pc`），因為公網 SSH 會間歇性逾時。連之前先確認本機 Tailscale 已連線；不在 tailnet 的機器用不了；實驗室主機只有 mazu 可以，見下一節。位址改在 transfer_MAC 的 `stow/core/.ssh/config`。
- 第一次連要接受 host key（`-o StrictHostKeyChecking=accept-new`）。
- SSH 預設 shell 是 cmd.exe；PowerShell 要用 `powershell -NoProfile -ExecutionPolicy Bypass -File <x>.ps1`。`irm ... | iex` 直接 pipe 在這裡會 `Access is denied`，改成先 `Invoke-WebRequest -OutFile` 再用 `-File` 跑。

# 從 mazu 連

在 mazu 上直接 `ssh swop`。它走使用者自己帳號的 Tailscale（[做法](../../tools/tailscale/userspace-on-shared-host.md)），共用 home 的其他主機雖然讀得到同一段 ssh 設定，但連不上。

- 連不上時在 mazu 查 `systemctl --user status tailscaled-mazu`，停了就 `restart`。服務正常但仍不通，再查 Tailscale 後台的節點金鑰是否過期、`tag:lab` 是否還在。
- 只開放 SSH；遠端桌面和其他機器不通是刻意的，不要放寬。

# Cursor Agent 更新

Windows 官方安裝器：`https://cursor.com/install?win32=true`（下載成 `.ps1` 再 `-File` 執行）。裝到 `%LOCALAPPDATA%\cursor-agent`，`cursor-agent` 與 `agent` 都在 PATH。安裝器提示缺 Git for Windows 只影響 private worker。
