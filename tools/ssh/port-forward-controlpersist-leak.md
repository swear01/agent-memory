---
title: 開了 ControlPersist 時，ssh -N -L 的轉送會留在背景
scope: tools/ssh
status: verified
updated: 2026-12-27
tags: [ssh, port-forward, tunnel, ControlMaster, ControlPersist, 轉送]
---

**症狀：** 腳本用 `ssh -N -L ... host &` 開臨時轉送，前景 ssh 很快自行結束，看起來像連線失敗，但本機 port 仍在監聽。用 `$!` 記下的 PID 已不存在，`kill` 關不掉轉送。

**原因：** SSH 設定有 `ControlMaster auto` 和 `ControlPersist` 時，這條連線會轉成背景 master（PPID 1），轉送跟著留到 `ControlPersist` 到期。

**做法：** 臨時轉送改用不共用的連線，不必改 SSH 設定：

```bash
ssh -N -o ControlMaster=no -o ControlPath=none -o ExitOnForwardFailure=yes -o BatchMode=yes \
  -L 127.0.0.1:LPORT:TARGET:RPORT host & S=$!
trap 'kill $S; wait $S' EXIT
```

先用 `ssh -G host | grep -i ^control` 看設定是否啟用共用。

**已經殘留時：** `lsof -nP -iTCP:LPORT -sTCP:LISTEN` 找出 PID，用 `ps -o command= -p PID` 確認是自己開的。只取消轉送用 `ssh -O cancel -L 127.0.0.1:LPORT:TARGET:RPORT host`；直接結束 master 會中斷共用它的其他連線。

**檢查：** 收尾後 `nc -z 127.0.0.1 LPORT` 應該失敗。
