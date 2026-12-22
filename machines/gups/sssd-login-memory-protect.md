---
title: ieda1/ieda2 登入保護：使用者塞滿機器或 SSSD 卡住時，root 仍能 SSH 登入
scope: machines/gups
machine: gups
status: active
created: 2026-11-28
updated: 2026-12-23
tags: [gups, ieda1, ieda2, sssd, freeipa, earlyoom, journald, cgroup, oom]
---

# ieda1 / ieda2：保護 FreeIPA 登入不被 EDA 作業拖死

2026-11-26 凌晨，ieda1（Rocky 8、cgroup v1、約 250 GiB RAM + 8 GiB swap）被數個同時執行、各佔 100 GiB 以上的 Innovus APR 作業把記憶體與 swap 吃光。SSSD 的 worker 被 watchdog 殺掉，主行程 PID 卻還在，所以 `systemctl` 仍認為 `sssd` 正常；`systemd-journald` 同時撞上 StartLimit 後維持 failed，日誌停更。結果 SSH 對所有 FreeIPA 學生帳號回 Access denied，再跳出密碼提示（看起來像帳號或本機存的密碼壞了，其實帳號與 IPA 都正常）。

## 容易誤判的點

- `sssd` 主行程活著不代表能查帳號。要看 worker（`sssd_nss`、`sssd_pam`、`sssd_be`）和 `sssctl domain-status`，不要只看 `systemctl is-active sssd`。
- SSH 先 Access denied 再要密碼，常見是 NSS/PAM 查不到 IPA 使用者，不是該學生密碼過期或終端機（例如 MobaXterm）存錯密碼。先在伺服器跑 `id <student-id>` 與 IPA 帳號狀態。
- Rocky 8 是 cgroup v1。`MemoryHigh` / `MemoryMin` 不會生效；真正卡住上限的是 `MemoryLimit=`（寫入 `memory.limit_in_bytes`）。drop-in 要同時寫 `MemoryLimit=` 與 `MemoryMax=`，後者是給將來 cgroup v2 用的。
- `user.slice` 的合計上限也包含 `user-0.slice`，cgroup v1 無法把子 slice 排除。所以 root 的 SSH session 要放在 `user.slice` 外面。
- `ps` 看不到的大量用量多半是檔案快取：slice 用量貼著上限是正常的，要看 `memory.stat` 的 `total_rss`。

## 現行設定（ieda1、ieda2 相同）

- 每人（`user-.slice.d/memory.conf`）：200G、`TasksMax=16384`、`CPUWeight=100`。所有使用者合計（`user.slice.d/`）：225G。兩者都含檔案快取。
- root 經 SSH 登入：`/etc/pam.d/sshd` 對 uid 0 改走 `/etc/pam.d/sshd-root`，不經 logind 和 `pam_sss`，session 留在 `system.slice/sshd.service`（上限 200G，也限制 root 自己的大型作業）。因此 `loginctl` 看不到 root 的 SSH session，也沒有 `XDG_RUNTIME_DIR`。root 的 cron、console、`su -` 仍在 `user-0.slice`（200G）；從一般帳號 `sudo` 或 `su` 則算在那位使用者的額度內，處理塞滿的機器時要直接 SSH 登入 root。
- CPU：`system.slice` 的 `CPUWeight=200`，`user.slice` 是 100。
- `/etc/ssh/sshd_config`：`MaxStartups 100:30:300`；檔尾 `Match User root` 設 `AuthorizedKeysCommand none`。OpenSSH 8.0 會先跑 `sss_ssh_authorizedkeys` 才讀本機金鑰檔，SSSD 卡住時 root 也會卡。新的全域設定要加在 `Match` 之前。
- `sshd.service.d/protect.conf`：`Restart=always`、`SYSTEMD_NSS_BYPASS_BUS=1`（下次啟動 sshd 才生效）。不要在這裡設負的 `OOMScoreAdjust`，所有使用者的作業都會繼承；sshd 主行程本來就是 -1000。
- 磁碟：`vm.dirty_bytes=4G`、`vm.dirty_background_bytes=1G`（`98-dirty-limit.conf`）。原本 40% RAM 可能要等一顆硬碟寫完。沒有改用 bfq。
- `earlyoom`：`-m 5,2 -s 100,100`，不用 `--prefer`，挑最大的行程；自身 `OOMScoreAdjust=-1000`。`vm.swappiness=10`，`vm.min_free_kbytes` 1 GiB。
- `sssd`、`systemd-logind` 和 IPA 服務（ieda1）的 `OOMScoreAdjust=-900`，`systemd-journald` 是 -800；`sssd-watchdog.timer` 每 2 分鐘檢查。
- fail2ban 的 `ignoreip` 含實驗室網段、管理者固定來源與跳板；校園無線網路不在內，被擋時改走實驗室主機。

## 還沒消除的延遲

sshd 換身分時會替 root 做 initgroups，仍會問 `sssd_nss`。SSSD 停掉時立即略過；若 `sssd_nss` 活著但沒回應，root 登入最多要等 SSSD 內建 watchdog 砍掉它兩次（估計約一分鐘）。不要用 `initgroups: files [SUCCESS=return] sss` 避開，有本機附加群組的使用者會失去 IPA 群組。

## 還原與驗證

- 還原：在該台執行 `bash /root/root-login-20261223/undo.sh`（備份是同目錄的 `before.tgz`）。
- 檢查：`bash /root/root-login-20261223/check.sh`；新開一條 root SSH，`grep memory: /proc/self/cgroup` 應是 `/system.slice/sshd.service`，一般帳號應是 `/user.slice/user-<uid>.slice/...`。
- 改 sshd 或 PAM 前，用 `unshare -m` 把假的、不回應的 socket 掛到 `/var/lib/sss/pipes`，在 127.0.0.1 開另一個 sshd 測；先留一條已開的 root 連線，並用 `systemd-run --on-active=300` 排定自動還原。
- 整機重開後的狀態尚未實測。

相關：[[freeipa-ieda-servers]]、[[recurring-hang]]、[[eda-environment]]
