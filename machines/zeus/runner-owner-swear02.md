---
title: Zeus 只用 su_zeus（swear02）登入；swear01 登入會拉起共用 home 的 user unit
scope: machines/zeus
machine: zeus
status: active
created: 2026-10-22
updated: 2026-12-22
tags:
  - hapi
  - runner
  - systemd
  - nfs
  - qmd
---

# 用哪個帳號登入

- 在 zeus 上做任何事都用 `ssh su_zeus`（swear02）。不要用 `ssh zeus`：這個別名登入的是 swear01。HAPI runner、`/var/tmp/hapi-zeus/runner.state.json`、session 程序都屬於 swear02，swear01 看不到 `/proc/<pid>/exe`，也讀不到 state，掃描 session 會得到空結果，被誤判成「沒有舊 session」。
- 用 `su_zeus` 驗證 runner：MainPID 要等於 `runner.state.json` 的 pid；`/var/tmp/hapi-zeus/runtime/` 只留現役和仍有 session 使用的版本。

# swear01 登入會拉起共用 user unit

- zeus 的 `/home` 是 NAS 的 NFS，和 mazu／athena／cthulhu／valkyrie 共用 `~/.config/systemd/user`。swear01 在 zeus 沒開 linger，平常沒有 user systemd；一旦登入，user manager 會啟動 `default.target.wants` 裡所有共用 unit。SSH `ControlPersist 1800` 會讓這個登入多留 30 分鐘。
  - `hapi-runner.service` 讀 `EnvironmentFile=/var/tmp/hapi-runner/runner.env`，屬於 swear02、權限 600，於是每 5 秒失敗一次：`Failed to load environment files: Permission denied`、`Failed with result 'resources'`。
  - `aig-gpu-runner`、`deepseek-gateway` 會真的在 zeus 上跑起來，`dgxvpn` 會一直失敗重啟。
- 防護（2026-12-13 起）：`hapi-runner.service` 加了 `ConditionHost=!zeus*`。`hapi-ctl.sh setup-systemd` 重寫 unit 時，舊版會洗掉手動加的條件；產生器已修正（見 swear01/shared-skills）。
- 另外三個 unit 用 drop-in `~/.config/systemd/user/<unit>.service.d/10-not-zeus.conf`（`[Unit]` 段 `ConditionHost=!zeus*`）擋住。`aig-gpu-runner.service` 會被 `~/AIG/ci/runner/runner.sh install` 重新產生，所以條件放在 drop-in，不要改 unit 本體。
- 驗證：`systemd-analyze condition 'ConditionHost=!zeus*'`，zeus 應不通過，mazu 應通過。
- 新增共用 user unit 時，如果它不該在 zeus 跑，同樣加 `10-not-zeus.conf`。
- 不小心用 swear01 登入了 zeus，就用 `ssh -O exit zeus` 關掉 control master，確認 `pgrep -u swear01 -f 'systemd --user'` 已結束。

# QMD index 屬於 swear02，要用 su_zeus 更新

- `/var/tmp/qmd-memory-zeus` 由 swear02 擁有（775），collection 指向 swear02 家目錄下的 `~/agent-memory`（swear02 自己的 checkout，不是 swear01 的 NFS home）。
- 症狀：用 `ssh zeus`（swear01）跑 `qmd update` 會報 `SQLITE_READONLY_DIRECTORY`；swear01 沒有 sudo，不能 chown。
- 正確做法：`ssh su_zeus`（swear02），在 `~/agent-memory` 以標準 QMD env 前綴跑 `qmd update`、`qmd embed`、`qmd search`。
- swear01 在 zeus 上的 `~/agent-memory` 是 valkyrie/cthulhu/mazu 共用的 NFS checkout，用 git pull 同步即可，不需要 zeus 專屬的 index。
