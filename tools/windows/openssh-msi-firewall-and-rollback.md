---
title: 安裝 Win32-OpenSSH MSI 後新 SSH 連線全部 timeout；MSI 不能直接降版
scope: tools/windows
status: active
updated: 2026-12-28
tags: [windows, openssh, sshd, firewall, msi]
---

Windows 內建的 OpenSSH 只隨功能更新變動（例如停在 `OpenSSH_for_Windows_9.5p2`），較新的版本要裝 PowerShell/Win32-OpenSSH 的 GitHub release（標為 Preview）。

## 症狀與原因

安裝後新連線都 timeout，不是 refused。MSI 把 `sshd` 服務改指 `C:\Program Files\OpenSSH\sshd.exe`，新增的防火牆規則 `OpenSSH SSH Server Preview (sshd)` 只開 `Profile=private`。內建規則 `OpenSSH-Server-In-TCP` 雖然涵蓋所有 profile，卻綁在 System32 的舊執行檔。網路若是 **Public**，兩條都不適用。

解法：另建一條規則，Program 指向 Program Files 的 `sshd.exe`、TCP 22，`-Profile` 只涵蓋需要的網路類型。

## 安裝後會變與不變的

- host key、`sshd_config`、`administrators_authorized_keys` 沿用 `C:\ProgramData\ssh`，known_hosts 不用改。
- MSI 把 ssh-agent 設成 Auto；不需要就改回原本的啟動類型。
- 內建版的檔案還在。確認 Machine PATH 中 `C:\Program Files\OpenSSH\` 排在 `System32\OpenSSH\` 前。
- Git for Windows 用自己內附的 ssh，不受影響。

## 之後升級與降版

MSI 之間升級會先移除舊版，再重建服務與只開 Private 的規則；自建的規則不受影響。MSI 不能直接降版，回退要先 `msiexec /x` 目前版本，再 `/i` 上一版。

只能遠端操作時，用 SYSTEM 排程工作安裝，不依賴目前的 SSH 連線；先註冊 15 分鐘後自動還原的 SYSTEM 工作，從另一台**開新連線**，用 `ssh -v` 確認是新版後才取消。

私人細節：用 `qmd.sh --private` 搜尋「Windows OpenSSH MSI 回退」
