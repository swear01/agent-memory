---
title: Windows 上 git／gh 經 SSH 認證失敗、PATH 舊了、WinGet 版本對不上
scope: tools/windows
status: active
updated: 2026-12-28
tags: [windows, git, github-cli, git-credential-manager, winget, path]
---

## GitHub 認證

- **`Unable to persist credentials with the 'wincredman' credential store`。** Git Credential Manager 在 SSH session 不能用；背景 runner 在桌面帳號下啟動的 agent session 也會這樣，即使有提升權限。`gh` 已登入時跑 `gh auth setup-git -h github.com`，讓 Git 改用 `gh` 的憑證，再用 `git ls-remote <私有 HTTPS repo> HEAD` 驗證。
- **`gh auth status` 回 `The token in default is invalid`。** 從另一台跑 `ssh -t <主機> gh auth login -h github.com -p https -w`，由使用者在網頁核准。核准後終端機若停在 `Press Enter to open`，要按 Enter 直到出現 `Logged in as` 才算完成。登入時選了讓 Git 用 GitHub 憑證，仍可能沒設好 helper，要另跑上面的 `setup-git`。
- 經 SSH 登入時 token 可能以明文存在 `gh` 的 `hosts.yml`。不要列印、同步或備份它。

## `git fetch` 在認證或 exec 後卡住

舊的 Git for Windows 設成 ExternalOpenSSH 時發生過，換 443、Git protocol 或 shell 都沒用。

- 先查 Git 實際呼叫的 ssh 與 repo 的 `core.sshCommand`。
- 改用 Git 內附的 ssh：`winget upgrade --id Git.Git --custom "/o:SSHOption=OpenSSH"`。安裝程式會沿用舊選項，必須明確指定。
- 暫時無法修好又需要更新時，用 [增量 bundle](../git/fetch-timeout-fallbacks.md)。

## PATH 與執行檔

- 長時間執行的程式看不到新的 User PATH。查登錄的 User PATH 與實際檔案，再重開 session。WinGet 的 portable 套件路徑含版本號，升級後會變。
- 安裝程式說已新增 alias，新 SSH 卻找不到指令：查 WinGet Packages 裡的執行檔與 WinGet Links 裡的入口。只缺入口時用 cmd 的 `mklink` 補回，不要重複加 PATH。
- 執行中的 exe 不能覆蓋，但 NTFS 可以先把它改名，再放入同名新檔。

## WinGet 登錄版本落後，拒絕升級

程式自我更新後，WinGet 記錄的還是舊版。強制升級前，把實際執行檔的 `Get-FileHash -Algorithm SHA256` 和 `winget show -e --id <套件> -v <實際版本> --source winget` 的雜湊比對，並查 `Get-AuthenticodeSignature`。確認是官方檔案後才用 `winget upgrade -e --id <套件> --version <目標> --source winget --force`。

私人細節：用 `qmd.sh --private` 搜尋「Windows CLI 與 GitHub 認證」
