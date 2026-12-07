---
title: DV Lab 機群只有 sshd 內建 PerSourcePenalties；登入失敗先看 journal
scope: machines/hapi-fleet
tags: [ssh, fail2ban, nis, login, troubleshooting]
status: active
created: 2026-11-22
updated: 2026-12-07
---

# DV Lab 機群只有 sshd 內建 PerSourcePenalties

2026-11-22 實查 zeus／valkyrie／athena／cthulhu／mazu：fail2ban 未安裝，sshguard、crowdsec、
denyhosts 皆 inactive，PAM 無 faillock／tally，`/etc/hosts.deny` 空，iptables 無針對 SSH 的 DROP。
但五台都是 Ubuntu 26.04／OpenSSH 10.2，預設啟用 `PerSourcePenalties`（authfail:5 noauth:1
grace-exceeded:10 min:15 max:600，未設 exempt list）：同一來源 IP 累積 ≥15 秒 penalty 就短暫拒絕連線，
log 為 `srclimit_penalise` / `drop connection ... penalty`。實際觸發幾乎都是 exceeded LoginGraceTime，
每次約 20 秒；是 per-host、per-IP，不經 NIS 同步。學生登不進去通常仍是密碼錯。
2026-11-22 b09901086 經 192.168.1.1 在 valkyrie 被擋過一次約 20 秒，同時擋到所有經 NAT 進來的人。

- 判斷：`sudo journalctl -t sshd -t sshd-session --since today | grep <user>`。每次都回
  `Failed password` 表示 sshd 有在驗密碼、沒被擋（被 ban 會是連線 timeout／refused）。
- 不知道帳號時：彙整 `Failed password for <user>`（排除 `invalid user`），再用
  `getent passwd | cut -d: -f1,3,5` 對中文姓名（GECOS）。不要印整筆 passwd，見 [[nis-account-query-safety]]。
- 帳號狀態只在 zeus `/etc/shadow` 用 awk 判斷 `!` 前綴與第 3/5/8 欄，不輸出 hash。
- 部分連線經 NAT，log 來源是 `192.168.1.1`／`192.168.50.1`（共用 IP）。PerSourcePenalties 應設
  `PerSourcePenaltyExemptList`，fail2ban 應設 `ignoreip`，否則一人打錯會擋到所有經 NAT 的人。
- 7 天內外部掃描極少（每台 invalid user 0–3 次），登入 99% 為 publickey；pam_faillock 可被拿學號鎖人，不建議。
- NIS（`MERGE_PASSWD=true`）讓帳密全機群共用，改密碼在 zeus 做後 `make -C /var/yp`；
  但封鎖（若有）屬各主機的防火牆，不會經 NIS 同步。

## 幫學生重設 NIS 密碼（2026-11-22 實作過）
- zeus：`printf 'user:pw\n' | sudo chpasswd -c SHA512` 後 `sudo make -s -C /var/yp`（YPPWDDIR=/etc、MERGE_PASSWD=true），產生 `$6$`（不要用預設的 yescrypt，見下方 yppasswd 條）。
- 驗證不印 hash：zeus `/etc/shadow` 第 2 欄與各 client `ypmatch user passwd.byname | cut -d: -f2` 各取 sha256 前 12 碼比對。
- 密碼在單一 shell 指令內生成、餵 chpasswd、組信件後 pipe 給 `himalaya -a ntu message send --no-save`，不落地、不輸出；學號帳號信箱為 `<學號>@ntu.edu.tw`。
- zeus 的 rpc.yppasswdd 有在跑，但 `yppasswd`（yp-tools 4.2.3）只認 DES/`$1$`/`$5$`/`$6$`：遇到 `$y$`（yescrypt）會把雜湊截斷後本機比對，舊密碼打對也一律回 `Sorry.`，請求不會送到 zeus（2026-11-30 嚴同學案例，原始碼 `get_hash_id`/`get_passwd_len`）。`chpasswd` 預設走 PAM 產生 yescrypt，所以重設給學生的密碼要用 `chpasswd -c SHA512`，學生才能自己 `yppasswd`。2026-11-30 zeus shadow：`$y$` 64 個、`$6$` 31 個。
- `yppasswd` 回 `Error while changing the NIS password`（請求有到 zeus、被伺服器拒絕）：先看 `sudo journalctl -t rpc.yppasswdd`（用 `su_zeus`，swear01 沒有 sudo）。2026-12-07 b09901086 在 valkyrie 的案例 log 是 ``now < minimum age``：rpc.yppasswdd（ypserv 4.2）的 `is_allowed_to_change` 遇到 `sp_min > sp_max` 就拒絕，而 zeus `login.defs` 為 `PASS_MAX_DAYS -1`，shadow 第 5 欄為空（-1）、第 4 欄為 0，0 > -1 必拒。當天 zeus 95 個有雜湊的帳號第 5 欄全空，`/etc/shadow.OLD` 停在 2023-10-12（上次成功）。修法是 `sudo chage -M 99999 <user>`，rpc.yppasswdd 直接讀 `/etc/shadow`，不用重建 map 或重啟；2026-12-07 經使用者同意已對 95 個帳號全部套用，並把 `login.defs` 改為 `PASS_MAX_DAYS 99999`（備份 `/etc/shadow.bak-20261207`、`/etc/login.defs.bak-20261207`；name:hash 欄位 checksum 前後一致）。學生本人尚未回報重試結果；之後新建帳號若第 5 欄又是空的會再中。和上一條 `Sorry.`（yescrypt、請求沒送出）是不同問題。
- 2026-11-30 實作：`chpasswd -c SHA512` 在 zeus 確實產生 `$6$`，四台 NIS map 與 zeus 一致。b09901086 兩次重設（11/22、11/30）都寄到學生的 r 學號信箱；地址不記在這裡，要用時從 11/22 的 session 逐字稿查。學生本人尚未回報 `yppasswd` 是否成功。
- 換信箱重寄時只重設**原帳號**密碼、寄到新信箱，不開新帳號（使用者明確要求）。學生換學號（b→r）時工作站帳號仍是舊學號。
- 2026-11-22 學生重設密碼後在 valkyrie 遇到 `Failed password`。當時四台 NIS 雜湊與 zeus 一致，帳號也未鎖定。SSSD 的 `proxy_child` 清掉環境，`pam_unix` 讀到 `x` 後改叫 `unix_chkpwd`，被 AppArmor 擋掉。四台已部署專用 PAM stack，臨時 NIS 帳號通過初始密碼、新密碼與舊密碼拒絕測試。學生本人未重登。細節見 [[ubuntu-upgrade-recovery-runbook]] 的 2026-11-22 修復段。

## 2026-11-22 已套用的 penalty 設定（五台）
- `/etc/ssh/sshd_config.d/50-persource-penalties.conf`：
  `PerSourcePenaltyExemptList 140.112.0.0/16,192.168.0.0/16`、`PerSourcePenalties min:30`（其餘維持預設 authfail:5、max:600）。
- 語意：penalty 以「連線」計、隨時間衰減。人手打密碼（每條連線 ~20 秒）累積不到 min，不會被擋；
  bot 快速重連約 10 次失敗後被擋，最長 10 分鐘。這是使用者選的「失敗約 10 次才擋、校內不擋」。
- zeus 的 sshd_config 是舊版、原本沒有 `Include`，已在第 1 行加上（備份 `/etc/ssh/sshd_config.bak-20261122`）。
  之後在 zeus 改 sshd 設定可以用 drop-in 了。
- 檢查：`sudo sshd -T | grep ^persourcepenalt`。
- 已寫入實驗室文件 `New Server Setup(private)` 第 8 節「SSH 登入保護」（DVLab-MIS Drive，2026-11-22）；之後改設定要同步更新該節。
