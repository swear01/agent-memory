---
title: "yppasswd 舊密碼打對仍回 Sorry.／Error while changing the NIS password，以及 PerSourcePenalties 的判斷"
scope: tools/ssh
status: active
updated: 2026-12-28
---

# yppasswd 改密碼失敗，以及 PerSourcePenalties 的判斷

## yppasswd
- yp-tools 4.2.3 只認 DES／`$1$`／`$5$`／`$6$`。遇 `$y$`（yescrypt）會截斷雜湊，舊密碼打對也回 `Sorry.`，請求不會送到 server。`chpasswd` 預設產生 yescrypt，NIS 帳號用 `chpasswd -c SHA512`，之後 `make -C /var/yp`。
- 回 `Error while changing the NIS password`：看 `journalctl -t rpc.yppasswdd`。
- log 是 `now < minimum age`：rpc.yppasswdd（ypserv 4.2）遇 `sp_min > sp_max` 就拒絕；`PASS_MAX_DAYS -1` 使 shadow 第 5 欄為空（-1），0 > -1 必拒。修法 `chage -M 99999 <user>`，不用重建 map；新帳號也要注意。

## OpenSSH PerSourcePenalties（10.x 預設啟用）
- log 為 `srclimit_penalise` / `drop connection ... penalty`，用 `journalctl -t sshd -t sshd-session --since today` 查。常見觸發是超過 LoginGraceTime。
- 每次回 `Failed password` 表示沒被擋；被 ban 會是 timeout／refused。
- 舊版 `sshd_config` 可能沒有 `Include`，drop-in 會無效；用 `sshd -T | grep ^persourcepenalt` 確認。
