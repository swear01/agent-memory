---
title: swop 久未開機後的補同步
scope: machines/swop
machine: swop
status: active
created: 2026-09-04
updated: 2026-12-22
tags:
  - windows
  - swop
  - sync
  - qmd
  - hapi
  - skillshare
---

# swop 久未開機後的補同步

swop 常關機，fleet 的批次作業會跳過它。開機後不要只看 HAPI 版本，逐項讀 live 狀態再補：HAPI Runner、`agent-memory`、Skillshare source、`Documents\transfer_MAC`、agy、QMD 索引、Pi 的 model ID、Codex 登入政策。

## QMD 索引整個不見

- 索引放在 `%LOCALAPPDATA%\Temp`。久未開機後，`index.yml` 只剩 `collections: {}`、0 份文件，lexical search 直接沒有結果。
- 先看 `qmd status` 的文件數。歸零時，把 `memory` collection（`path: C:/Users/<user>/agent-memory`、`pattern: "**/*.md"`）寫回 `index.yml`。
- 執行 `qmd update` 與 `qmd embed -c memory`（837 份，GPU 約 1 分鐘），再用 `qmd search` 讀回。

## Skillshare source 不在 main

- 本機 `main` 與 `origin/main` 分歧（各幾百個 commit），source 停在本機分支。
- 確認 `git rev-list --count origin/main..HEAD` 為 0 且工作樹乾淨後，用 `git merge --ff-only origin/main`，再 `skillshare sync`。

## transfer_MAC 在這台 fetch 不了

- Remote 是 HTTPS。SSH session 與 HAPI 桌面 session 都會回 `Unable to persist credentials with the 'wincredman' credential store`。
- 這台的 GitHub SSH key 也沒有該 repo 權限（`Permission denied (publickey)`）。
- 改用增量 bundle：Mac 端 `git bundle create x.bundle <swop-HEAD>..origin/main`，scp 到 swop，再 `git bundle verify`、`git fetch x.bundle refs/remotes/origin/main:refs/remotes/origin/main`、`git merge --ff-only origin/main`。做法細節見 [Git fetch 與 Skillshare pull](swop-git-fetch-and-sync.md)。
- `.skillshare/skills` submodule 指標差異不影響 fast-forward。

## HAPI 升級

- 沒有 child session 時，可以一次完成 HAPI 升級：核對 SHA-256、把舊 exe 改名、放入新 exe、`Stop-ScheduledTask`、只停 cmdline 為 `runner start-sync` 且沒有 `--started-by` 的 PID、`Start-ScheduledTask`。
- 等 `runner.state.json` 的版本與 PID 對上，之後才刪舊 exe 與 `.hapi\runtime\<舊版>`。
