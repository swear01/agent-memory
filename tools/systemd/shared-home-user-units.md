---
title: 共用 NFS home 的 user unit 在別台主機被拉起：看似可行、其實不行的條件
scope: tools/systemd
status: active
updated: 2026-12-28
tags: [systemd, user-unit, nfs, ConditionHost, linger, ssh]
---

# 共用 NFS home 的 user unit 在別台主機被拉起

- 症狀：只是用 SSH 登入某台主機，就出現一批服務，或每 5 秒失敗一次：`Failed to load environment files: Permission denied`、`Failed with result 'resources'`。
- 做法：用 drop-in `~/.config/systemd/user/<unit>.service.d/10-host.conf`，在 `[Unit]` 段寫 `ConditionHost=!<host>*`。
- 驗證：`systemd-analyze condition 'ConditionHost=!<host>*'` 在該主機應不通過，在其他主機應通過。
- SSH `ControlPersist` 會讓這個登入多留一段時間：`ssh -O exit <host>` 關掉 control master，確認 `pgrep -u <user> -f 'systemd --user'` 已結束。

## 看似可行、其實不行的條件

- `ConditionPathExists=<env 檔>`：檔案存在但屬於別的帳號時，條件照樣通過，接著仍因權限失敗。
- `EnvironmentFile=-<env 檔>`：會忽略讀取失敗，服務在沒有 token 的情況下啟動，搭配 `Restart=always` 就一直重啟。
- 只寫 `ConditionUser=`：同一個帳號登入每台主機都一樣。

某台主機要改由另一個帳號跑同一份 unit 時，可用「任一成立就啟動」的 `ConditionHost=|!<host>*` 加 `ConditionUser=|<other-user>`（未驗證）。

相關誤判：用另一個帳號查服務時，看不到別人的 `/proc/<pid>/exe`，也讀不到權限 600 的狀態檔，掃描得到空結果。這不代表「沒有程序」，要用服務所屬的帳號查。

私人細節：用 qmd.sh --private 搜尋「runner 所屬帳號 user unit」
