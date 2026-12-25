---
title: Grok box（hub 上的 grok）的 HAPI runner：連線、升級與離線
scope: machines/hapi-fleet
status: active
updated: 2026-12-25
tags: [hapi, grok, grok-bot, gbot, runner, upgrade, supervisor, offline]
---

# Grok box 的 HAPI runner

`grok` 屬於機群，每次升級都要包含它；`hapi-ctl.sh` 沒有這個目標，`update all` 不會更新它。它是 Grok Bot 的雲端 VM（x86_64），沒有 SSH。

## 連線

- 在線時：直接從 HAPI 對 `machine=grok`、目錄用它的家目錄開 session（`spawn_peer`），優先用這個。已確認 OpenCode 能回覆；由這種 session 升級自己的 runner 尚未試過，下面的 TERM 步驟會不會連帶停掉它也未知。
- 離線時：`spawn_peer` 回 `no hub machine matched machine=grok`。改從裝有 `gbot` 的 Mac 傳訊息給名為 `HAPI` 的 Bot，請它在 box 上執行：

```bash
n=$(uuidgen); gbot send HAPI --client-nonce "$n" '<指令>' >/dev/null
gbot wait HAPI --client-nonce "$n" --interval-ms 10000 --timeout-ms 240000 --full
```

第一則回覆常只是「先查一下」；用輸出的 cursor 接 `gbot wait HAPI --after <cursor>` 等真正結果。訊息裡寫明不可顯示密鑰，也不要用聊天傳 token。Bot 說完成不算數，要在 hub 的 `/api/machines` 核對。

## runner

- 啟動：`.bashrc` 開 shell 時跑 `hapi-runner-ensure`，它確認 bash 迴圈 `hapi-runner-supervise` 在跑。沒有 systemd 或 cron。
- `HAPI_HOME` 是 `~/.config/hapi-grok`，環境檔是 `~/.config/hapi-runner/runner.env`。不要放回 `/var/tmp`，那裡的檔案消失過，runner 因此不上線。

## 升級

1. 下載 `hapi-linux-x64-baseline.tar.gz`，核對 `checksums.txt`，備份舊的 `~/.local/bin/hapi`，再於同目錄用 `mv` 原子替換。
2. 舊 runner 會自己交接給新版並脫離 supervisor，迴圈每 5 秒印一次 `Runner already running with matching version`。確認 `runner.state.json` 的 PID 是 `runner start-sync`、沒有 `--started-by`，只對它送一次 TERM，supervisor 會接手。
3. 檢查：runner 的父程序是 supervisor，hub 顯示新版且 5 分鐘後仍在線，再開一個 OpenCode session 看能否回覆。2026-12-25 時 Codex 未安裝、Claude 未登入、Cursor 回 `Authentication required`，不能拿來測試。

## 離線

hub 顯示離線約 20 分鐘，runner log 卻只有幾秒斷線，可能是 VM 閒置時整台暫停（未證實）。先傳一則 `gbot` 訊息，再看 hub 是否恢復在線；恢復了就不必修 runner。
