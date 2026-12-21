---
title: Fleet managed agent CLI 升級方式與陷阱
scope: tools/cli
status: active
confidence: high
created: 2026-12-19
updated: 2026-12-22
tags:
  - fleet
  - upgrade
  - codex
  - claude
  - grok
  - agy
---

## 各工具的更新入口

- **Codex（Linux）**：安裝到版本化 prefix `~/.local/codex-<version>`（`npm install -g --prefix ~/.local/codex-<version> @openai/codex@<version>`），先用該 prefix 的 `bin/codex --version` 驗證，再切換 `~/.local/bin/codex` 與對應 nvm `bin/codex` 連結；舊 prefix 保留。Mac 直接更新 `~/.npm-global` 的 npm 全域安裝。
- **Claude（Linux）**：`~/.local/lib/claude-code` 指向 nvm node 目錄內 package 的 `bin/claude.exe`，`~/.local/bin/claude` 是 stow 入口。npm 更新前先移除 nvm 的 `bin/claude` symlink，否則 npm 會因 EEXIST 拒絕。直接用 `~/.nvm/.../bin/npm` 時若 PATH 裡的 node 來自別的版本（zeus、oracle 有 `/usr/local/bin/npm` 指向其他 nvm），`npm prefix -g` 會跑掉，必須改用 `PATH=<nvm>/bin:$PATH npm install -g ...`。更新後重新接回 symlink，並確認該機有 claude-relink cron／timer；zeus 曾缺 relink 且入口仍是舊的 149-byte wrapper，需從 transfer_MAC `stow/core/.local/bin/claude` 還原。
- **grok / agent / cursor-agent（unified Grok Build CLI）**：`grok update` 直接升到 latest，會更新 `~/.grok/downloads/agent-host-<ver>-<platform>` 與 `~/.grok/bin/agent-host` 連結；NFS 共用 home 只寫一次，再逐台讀回。
- **agy（Linux）**：`curl -fsSL https://antigravity.google/install.sh | bash`。binary 已存在時 installer 會拒絕並要求先刪，先 `mv ~/.local/bin/agy /var/tmp/agy-<old>.old` 再安裝；登入狀態在 `~/.gemini/antigravity-cli` 不受影響。
- **swop（Windows）**：codex 用 node 目錄的 `npm.cmd install -g`；claude 與 agy 走 winget（winget 的 claude 版本可能落後 npm registry）；grok 用 `grok update`；ctx7 也用 `npm.cmd install -g`，每次裝完刪掉同目錄的 `ctx7.ps1`，否則 PowerShell 回 `running scripts is disabled on this system`，刪掉後會改用 `ctx7.cmd`。公開 SSH 逾時時改用 Tailscale `stanl@100.69.9.16`，PowerShell 走 `scp .ps1` 再 `powershell -File`。
- **NFS 共用 home**：swear01 四台共用 home，由 mazu 寫入一次再逐台驗證；剛寫入的檔案在另一台可能因 NFS cache 短暫看不到或讀到舊版，重讀即可，不要重複安裝。

## 驗證與 Codex catalog

每台以 live `--version` 驗證。Codex CLI 更新後用 canonical updater 重建 catalog（`CODEX_HOME=~/.codex python3 ~/.codex/scripts/update-model-catalog.py`，或 transfer_MAC `scripts/sync-ai-agent-configs.py render-codex-models`）；render 在 Linux 若 transfer_MAC 子模組未初始化，改用 `~/.config/skillshare/skills/shelf/tools/codex-model-catalog/scripts/update-model-catalog.py` 或直接跑已安裝的 `~/.codex/scripts/update-model-catalog.py`。catalog 由 updater 查詢當時 live catalog 產生，不要手改 JSON。
