---
title: 不改腳本，讓寫死的 ssh <host> 走 ProxyJump
scope: tools/ssh
status: active
updated: 2026-12-28
tags: [ssh, ProxyJump, ControlMaster, wrapper]
---

讓寫死 `ssh <host>` 的腳本不改就走跳板：做一個 `ssh` 包裝放在 PATH 最前面 `exec /usr/bin/ssh -F <cfg> "$@"`，cfg 裡替目標加 `ProxyJump` 與 ControlMaster，最後一行 `Include ~/.ssh/config` 承接原本的 User 與金鑰。
