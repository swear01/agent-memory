---
title: swop Git fetch 卡住、增量 bundle 與 skill junction 核對
scope: machines/swop
machine: swop
status: active
created: 2026-09-04
updated: 2026-12-22
tags:
  - windows
  - git
  - ssh
  - skillshare
  - git-bundle
---

# Git fetch 與 Skillshare pull 卡住

## 增量 bundle（GitHub fetch 卡住時）

- GitHub fetch 卡住，且 LAN SSH 可達時，來源端可製作以對方 commit 為 prerequisite 的增量 bundle。
- 兩端都要驗 bundle。目標 source clean 時才 fetch／fast-forward，再 `skillshare sync`。
- 不要終止別人的 pull。

## 舊 Git for Windows 的 ExternalOpenSSH 卡住

- 舊 Git for Windows 使用 ExternalOpenSSH 時，Git 子程序曾在認證／exec 後卡住。換 443、Git protocol 或 shell 皆未改善。
- 先查 Git 子程序實際使用的 SSH 與 repo-local `core.sshCommand`。
- 用 `winget upgrade --id Git.Git --custom "/o:SSHOption=OpenSSH"` 改走隨 Git 發行的 MSYS SSH。Installer 可繼承舊選項，須明確指定。
- 升級後，再驗同一 repo 的 `git fetch` 與 `skillshare pull`。
- 系統 sshd 是另一條路；其版本與防火牆見 [OpenSSH MSI](openssh-msi-upgrade.md)。
- 既有 PortableGit 臨時副本已退役，不從舊路徑復原。

## 遠端 shell 與 PowerShell quoting

- 遠端預設 shell 是 cmd。PowerShell 授權指令若傳輸 quoting 失敗，可用 UTF-16LE 的 `-EncodedCommand`，或 scp 腳本，或寫無敏感內容的本機暫存 log 再讀回。
- CLI 輸出經 SSH 變成 CLIXML 時，不要以畫面空白判斷命令未執行。

## Skill junction 核對

- SSH PowerShell 讀 junction 失敗時，以同機真實 HAPI Runner principal 的 list-directory RPC 核對。
- source 可讀，或只有 SSH 失敗，都不能證明技能於 Runner 看得到。
