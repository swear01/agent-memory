---
title: "swop SSH goes over Tailscale"
scope: machines/swop
machine: swop
status: active
confidence: high
created: 2026-11-17
updated: 2026-12-22
tags:
  - ssh
  - tailscale
  - windows
  - cursor-agent
---

# 連線路徑

- `ssh swop` 走 Tailscale（主機名 `swear01-pc`），因為公網 SSH 會間歇性逾時。連之前先確認本機 Tailscale 已連線；不在 tailnet 的機器用不了。位址改在 transfer_MAC 的 `stow/core/.ssh/config`。
- 第一次連要接受 host key（`-o StrictHostKeyChecking=accept-new`）。
- SSH 預設 shell 是 cmd.exe；PowerShell 要用 `powershell -NoProfile -ExecutionPolicy Bypass -File <x>.ps1`。`irm ... | iex` 直接 pipe 在這裡會 `Access is denied`，改成先 `Invoke-WebRequest -OutFile` 再用 `-File` 跑。

# Cursor Agent 更新

Windows 官方安裝器：`https://cursor.com/install?win32=true`（下載成 `.ps1` 再 `-File` 執行）。裝到 `%LOCALAPPDATA%\cursor-agent`，`cursor-agent` 與 `agent` 都在 PATH。安裝器提示缺 Git for Windows 只影響 private worker。
