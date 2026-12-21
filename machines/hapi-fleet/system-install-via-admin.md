---
title: 實驗室主機的系統工具統一用管理員帳號安裝，不在 swear01 另裝一份
scope: machines/hapi-fleet
tags: [install, sudo, admin, cuda, conda, fleet]
status: active
created: 2026-10-26
updated: 2026-12-22
---

使用者規則：在實驗室主機上，給大家共用的工具（toolkit、compiler、CLI、系統套件，例如 CUDA/nvcc）一律用管理員帳號在系統層級裝一份。不要在 swear01 的 conda、`~/.local` 或 home 目錄裡另外裝一份，避免重複的檔案。

- 管理員帳號是 `ssh su_<host>`（User `swear02`）。每次變更前核對目前權限。
- 一般帳號 `ssh <host>`（swear01）在這四台都沒有 sudo。沒有 sudo 不是在使用者層安裝的理由，應改用 `su_<host>`。
- 安裝前先看既有的維護計畫，例如 [[machines/hapi-fleet/ubuntu-gpu-maintenance-plan]]，裡面可能已經定好版本和安裝來源。NVIDIA、CUDA、container toolkit 的 hold 曾依維護窗口調整，查 live `apt-mark showhold`。
- 不只安裝：任何需要 root 的維運（殺別的 process、`nvidia-smi` reset、看 `/proc/<pid>/stack`、`journalctl -k`、重開機）也用 `su_<host>`。實例：[[machines/hapi-fleet/gpu-wedge-unkillable-process]]。
- 單一專案自己的相依套件（專案的 venv、conda env）不在這條規則的範圍內。
- 實例：[[machines/zeus/cuda-toolkit-system-install]]、[[machines/hapi-fleet/earlyoom-nis-dynamicuser]]。

Mazu 的 `su_mazu` 是管理帳號，`mazu` 是一般帳號。看到 `sudo: I'm sorry swear01. I'm afraid I can't do that` 表示此帳號未獲 sudo，改走原授權管理入口，不嘗試密碼或 TTY。管理帳號未經 sudo 也可能讀不到系統 journal；用 `sudo -n journalctl -k -b --no-pager` 取得證據。

- athena（與 mazu 共用家目錄）的 `~/.ssh/config` 有 `Host su_mazu`，用專用金鑰 `~/.ssh/su_mazu_admin_ed25519`。
- 同一份 config 也有 `su_zeus`、`su_athena`、`su_valkyrie`、`su_cthulhu`（LAN 位址），共用這把金鑰。swear02 的 home 是 NFS 共用，所以它可登入這五台，不只 mazu。
