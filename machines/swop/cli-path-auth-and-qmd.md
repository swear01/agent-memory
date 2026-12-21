---
title: swop CLI PATH, authentication, QMD, and HAPI runner
scope: machines/swop
machine: swop
status: active
confidence: high
created: 2026-09-04
updated: 2026-12-22
tags:
  - windows
  - path
  - github-cli
  - git-credential-manager
  - qmd
  - hapi
  - winget
---

# SWOP：舊環境、服務主體與 live 驗證

## PATH 與舊 process

- 長時間存在的 HAPI/Codex process 不讀新的 User PATH。找不到 qmd/gh 時，先查 User PATH、WinGet ownership 與實際執行檔；可臨時 prepend 已確認的目錄，或重開新 session。Node portable 路徑會隨 WinGet 版本更動。
- 在 Windows 驗 agent-memory 的 full-Git-history validator 時，PowerShell 要設 `PYTHONUTF8=1`，以免 CP950 在開始驗內容前失敗。

## GitHub 認證

- Git GCM OK 不代表 GitHub CLI 登入。需要持久 `gh` 認證時，走官方 device flow；`gh auth status`、repo API 與 Git transport 分開確認。
- Classic token scopes 不足會被 `gh auth login --with-token` 拒絕。臨時 CLI 授權不等同持久登入。
- 不列印或手動搬運 GCM 憑證。

## QMD

- QMD 能 lexical search 不代表 embeddings 齊全。先讀當前 config 與 status。
- Windows bash 用 `COMPUTERNAME` 取小寫 host，不能照搬 `hostname -s`。本機 QMD config/cache 在 `%LOCALAPPDATA%\Temp\qmd-memory-<host>`。
- 集合名稱用 `memory`。新 config 忘了建 collection 會回 `Collection not found: memory`。
- SWOP 的 RTX 3060 已驗 GPU embed。`QMD_FORCE_CPU=1`／`QMD_EMBED_PARALLELISM=1` 只在實測 GPU 路徑失敗時作 fallback，不要把例行 embed 改成 CPU。
- 索引整個不見（久未開機）的補救見 [swop 久未開機後的補同步](swop-post-boot-resync.md)。

## HAPI runner

- 運行中的 HAPI exe 被鎖時，不能直接 Copy-Item 覆蓋。NTFS 可把已核准的舊檔重新命名，再放同名新檔。
- 換 runner 前，依 runbook 保留已知 backup，查 active session 與 PID。透過原 `HAPI Runner (SWOP)` Scheduled Task 恢復，確認 machine identity、Hub heartbeat 與實際 Agent canary。
- SSH 或 HAPI 可見性要分別驗。不同 NAT 網段的歷史 LAN IP 不可直接當當前路由。

## PowerShell 腳本

- 不要把輔助函式取名 `H`，那是 `Get-History` 的別名，每次呼叫都會噴 binding 錯誤。

## WinGet portable 與 PATH

- **登錄版本落後實際執行檔，WinGet 拒絕升級。** 用 `Get-Command` 找 live binary，查版本；將 `Get-FileHash -Algorithm SHA256` 與同版本的 `winget show -e --id Google.AntigravityCLI -v <installed-version> --source winget` 對照，再核 `Get-AuthenticodeSignature`。確認是官方套件版本漂移後，才用 `winget upgrade -e --id Google.AntigravityCLI --version <target-version> --source winget --force`。用新 SSH 驗 `where agy`、版本與 WinGet 登錄。
- **安裝器說新增 alias，新 SSH 卻找不到 claude。** 先查 WinGet Packages 中的官方 `claude.exe`、WinGet Links 中的入口與 User PATH。已確認缺 Links 入口時，用 cmd.exe `mklink` 對確切版本的官方 binary 恢復原入口，再於新 SSH 核對 `where claude` 與 `claude --version`。不要重複新增 PATH。
