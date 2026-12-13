---
title: Zeus 只用 su_zeus（swear02）登入；swear01 登入會拉起共用 home 的 user unit
scope: machines/zeus
machine: zeus
status: active
created: 2026-10-26
updated: 2026-12-13
tags:
  - hapi
  - runner
  - systemd
  - nfs
---

- 在 zeus 上做任何事都用 `ssh su_zeus`（swear02）。不要用 `ssh zeus`：這個別名登入的是 swear01。HAPI runner、`/var/tmp/hapi-zeus/runner.state.json`、session 程序都屬於 swear02，swear01 看不到 `/proc/<pid>/exe`，也讀不到 state，掃描 session 會得到空結果，被誤判成「沒有舊 session」。
- swear01 登入的副作用：zeus 的 `/home` 是 NAS 的 NFS，和 mazu／athena／cthulhu／valkyrie 共用 `~/.config/systemd/user`。swear01 在 zeus 沒開 linger，平常沒有 user systemd；一旦登入，user manager 會啟動 `default.target.wants` 裡所有共用 unit。SSH `ControlPersist 1800` 會讓這個登入多留 30 分鐘。
  - `hapi-runner.service` 讀 `EnvironmentFile=/var/tmp/hapi-runner/runner.env`，在 zeus 上屬於 swear02、權限 600，於是每 5 秒失敗一次：`Failed to load environment files: Permission denied`、`Failed with result 'resources'`。
  - `aig-gpu-runner`、`deepseek-gateway` 會真的在 zeus 上跑起來，`dgxvpn` 會一直失敗重啟。
- 2026-12-13 的防護：`hapi-runner.service` 加了 `ConditionHost=!zeus*`，產生器修正見 swear01/shared-skills#95（`hapi-ctl.sh setup-systemd` 重寫 unit 時，舊版會洗掉手動加的條件）。另外三個 unit 用 drop-in `~/.config/systemd/user/<unit>.service.d/10-not-zeus.conf`（`[Unit]` 段 `ConditionHost=!zeus*`）擋住；`aig-gpu-runner.service` 會被 `~/AIG/ci/runner/runner.sh install` 重新產生，所以條件放在 drop-in，不要改 unit 本體。用 `systemd-analyze condition 'ConditionHost=!zeus*'` 驗證：zeus 不通過，mazu 通過。
- 新增共用 user unit 時，如果它不該在 zeus 跑，同樣加 `10-not-zeus.conf`。不小心用 swear01 登入了 zeus，就用 `ssh -O exit zeus` 關掉 control master，確認 `pgrep -u swear01 -f 'systemd --user'` 已結束。
- 用 `su_zeus` 驗證 runner：MainPID 要等於 `runner.state.json` 的 pid，`/var/tmp/hapi-zeus/runtime/` 只留現役和仍有 session 使用的版本。
