---
title: 多台主機共用一份 NFS EDA 安裝：NFS 不通拖住開機、ARM compiler 缺 i386 library、容器占住 license
scope: domains/eda
status: active
updated: 2026-12-28
tags: [eda, synopsys, cadence, nfs, license, flexlm]
---

# 多台主機共用一份 EDA 安裝

- NFS 路徑不要放進 `/etc/environment`、早期開機服務或非登入的 zshenv：NFS 不通時會連開機和 SSH 一起卡住。改用 `/etc/profile.d/`。
- 工具附的 `lmstat` 回 socket error，不一定是 license server 壞了。換另一套工具附的 `lmstat` 查同一個 server 和 feature。
- 下載入口的 API 回 401 不代表沒有權限，可能是沒走完整的 SSO callback。

## 相容性

- ARM compiler 需要 i386 的 `libxt6t64`、`libxtst6`、`libxp6`。Ubuntu 26.04 上舊 `libxp6` 依賴過渡套件 `multiarch-support`；先模擬安裝，確認不會移除或升級既有套件。
- 直接殺 Docker CLI 會留下容器和它占用的 license。用 `--cidfile` 記住容器，在 trap 裡只停那一個。
- 容器用 host network 時若 RPC 報 bind error，查短主機名稱是否被解析到公網或 NAT 位址。

## 驗證

- VC Formal 這類工具會吃掉 heredoc 的 stdin，後面的 assertion 可能根本沒跑；加 `</dev/null`。結果要看到 proven 且 non_vacuous。
- IC Workbench 只能選取、不能編輯時，查 `cell edit_state 1`。

相關：[舊版工具與新版 glibc、PrimeTime 缺 libsasl2](old-eda-binaries-on-new-glibc.md)、[VCS 與 GCC 15](vcs-gcc15-and-bubblewrap-link.md)

私人細節：用 `qmd.sh --private` 搜尋「shared nfs eda tree」。
