---
title: "常駐 Mac 上的網站時好時壞：`sleep 0` 仍會睡，要用 `disablesleep 1`"
scope: tools/macos
status: active
updated: 2026-12-28
---

# 常駐 Mac 上的網站時好時壞：主機其實在睡

- 查 `pmset -g log`。`sleep 0`、`standby 0` 時仍可能出現 Maintenance Sleep／`Sleep Service Back to Sleep`，之後因 `Enet.Service` DarkWake 恢復，看起來像網路不穩。
- 常駐主機用 `sudo pmset -a disablesleep 1`；用 `pmset -g` 和 `ioreg` 的 IOPMrootDomain 確認顯示 1／Yes。撤回為 `sudo pmset -a disablesleep 0`。
- 未做強制睡眠或重開驗證，也未查明 Maintenance Sleep 的觸發原因。[pmset 原始碼](https://github.com/apple-oss-distributions/PowerManagement/blob/main/pmset/pmset.m)

## LaunchDaemon `spawn scheduled` 或 `EX_CONFIG`，而且沒有 Caddy 日誌

plist 設了 `UserName`（如 `_www`）時，先查 stdout／stderr 目標檔能否由該帳號開啟。預先建檔為 `_www:_www`、mode 640，再 `sudo launchctl kickstart system/<service-label>`。

## 同一份靜態網站放兩個地方

用同一次 GitHub Pages run 的 `github-pages` artifact（內含 `artifact.tar`），避免兩邊版本不同。

私人細節：用 `qmd.sh --private` 搜尋「Caddy」。
