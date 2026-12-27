---
title: 多台機器升級 agent CLI（Codex、Claude、agy、Pi）的陷阱
scope: tools/cli
status: active
updated: 2026-12-28
tags: [upgrade, codex, claude, agy, pi, nfs, windows]
---

# 多台機器升級 agent CLI 的陷阱

升級前先沿實際使用者的 PATH、`command -v`、symlink 與套件 ownership 找出真正入口。保留執行中 session 與原 binary，用新程序驗證；不必為更新而重啟管理它們的服務。

## 各工具

- **Codex（Linux）**：裝到版本化 prefix，再切換連結，舊 prefix 保留：`npm install -g --prefix ~/.local/codex-<version> @openai/codex@<version>`。先用該 prefix 的 `bin/codex --version` 驗證，再切 `~/.local/bin/codex` 與 nvm 的 `bin/codex`。
- **Claude（npm）**：若 nvm 的 `bin/claude` 是自己建的 symlink，更新前先移除，否則 npm 會因 `EEXIST` 拒絕。更新後接回。
- **Claude（npm 11）升級後不能執行，`bin/claude.exe` 只有約 1 KB（正常約 340 MB）。** npm 11 跳過 install scripts，留下佔位檔。重裝並放行：`npm i -g @anthropic-ai/claude-code@<version> --allow-scripts=@anthropic-ai/claude-code`。在套件目錄跑 `node install.cjs` 不一定救得回來（`was cut off. Install again.`）。
- **agy（Linux）**：`curl -fsSL https://antigravity.google/install.sh | bash`。binary 已存在時 installer 會拒絕，先把 `~/.local/bin/agy` 移走再安裝；登入狀態在 `~/.gemini/antigravity-cli`，不受影響。
- **Pi**：`npm install -g --ignore-scripts @earendil-works/pi-coding-agent@<version>`。若 `bin/pi` 是自己建的 wrapper symlink，且套件裝在同一個 prefix，即使加 `--no-bin-links`，npm 仍會刪掉它；更新後要接回。

## npm 裝到別的地方

`npm prefix -g` 與 live PATH 不一致時，套件會裝到另一套 node。常見原因是 `/usr/local/bin/npm` 指向別的 nvm 版本。用 `PATH=<nvm>/bin:$PATH npm install -g ...`，或明確指定 prefix。

## npm 說最新版是舊版，新版回 `E404`

別台已經裝好同一版時，多半不是 registry 落後，而是 agent 的受限 shell 沒有網路：npm 不報網路錯誤，改用快取的舊 metadata 回答，指定官方 registry 也一樣。在同一個 shell 跑 `curl -sS -o /dev/null -w '%{http_code}\n' https://registry.npmjs.org/<package>/<version>`；`Could not resolve host` 就換到有網路權限的 shell 重裝，不用改 npm 設定。

## NFS 共用 home

- 由一台寫入一次，再逐台驗證。剛寫入的檔案在另一台可能因 cache 短暫看不到或讀到舊版，重讀即可，不要重複安裝。
- 原地更新回 `EBUSY`：npm 刪不掉仍被程序使用的 `.nfs*`。改裝到版本化 prefix 再切連結，不要殺使用中的程序。
- npm 會刪掉舊的 Claude binary，其他主機上執行中的 session 可能因此失效。更新前先在同一個檔案系統 `ln` 一份硬連結，並把入口 symlink 暫時指過去；裝好驗證後再指回。等各主機都沒有程序使用舊版，才刪硬連結。

## Windows

- Codex 用 `npm.cmd install -g --prefix %USERPROFILE%\.npm-global @openai/codex@<version>`。裝在 WinGet 的 node 目錄下，路徑會超過 260 字元，沙箱啟動不了。
- `.ps1` 被擋（`running scripts is disabled on this system`）：改用 `npm.cmd`／`codex.cmd`，或刪掉該工具的 `.ps1`，PowerShell 就會改用 `.cmd`。每次重裝都會再出現。
- winget 的 claude 版本可能落後 npm registry。
- winget 升級 Node LTS 回 `A newer package version is available ... but it does not apply to your system or requirements`（0x8A15002B）：舊的是 zip 版，新版只剩 MSI。用 `winget install --id OpenJS.NodeJS.LTS -e --installer-type wix --force`，再把全域 npm 工具重裝到固定 prefix（例如 `%USERPROFILE%\.npm-global`），不要放在版本化的 node 目錄。換完先搜尋啟動腳本裡寫死的舊 node 路徑。
- 讀 model catalog 明確用 UTF-8，避免預設 cp950。

## 驗證

每台對每個入口（PATH、wrapper、npm bin）各跑一次 `--version`。執行中的 session 要重開或 resume 才會用新 binary，重開前先記下它掛著的背景等待，恢復後重新掛上。帶 `--chrome-native-host` 的 Claude 程序是瀏覽器擴充功能的橋接，不是 session，不必殺。model catalog、登入與實際推論要分開讀回。

私人細節：私人庫 `machines/hapi-fleet/agent-tools-upgrade.md`
