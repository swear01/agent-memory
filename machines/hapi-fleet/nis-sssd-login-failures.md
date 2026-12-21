---
title: NIS 與 SSSD 登入失敗：離線快取、NSS/PAM 與 NIS master 無回應
scope: machines/hapi-fleet
project: hapi
status: active
created: 2026-08-23
updated: 2026-12-22
tags:
  - nis
  - sssd
  - nss
  - pam
  - apparmor
  - ypbind
  - zeus
  - ssh
  - sudo
---

# NIS 與 SSSD 登入失敗

## NIS master 接受連線但不回話

- 症狀：zeus 卡死，但 TCP 仍可建立。`id`、`sudo`、SSH 登入等待數十秒。HAPI Codex 報 `engine.sock ENOENT`（`User=` 解析帳號變慢）。EDA 工具報找不到 license server。先測 zeus 的 SSH banner 與 `ypwhich`，不要先修 Codex 或 license。
- 原因：`sssd_be` 是單執行緒，卡在 libnsl 時被 watchdog 反覆終止。`offline_timeout=2` 又讓它一離線就回去重試。`shadow: files systemd nis sss` 讓 `pam_systemd` 的 `getspnam` 繞過 SSSD 直接等 NIS（gdb backtrace 證實），而 NIS 沒有這項資料。
- 現行設定（mazu、athena、valkyrie、cthulhu）：`90-dvlab-nis-retry.conf` 為 `timeout=30`、`entry_cache_timeout=86400`、`offline_timeout=60`、`offline_timeout_max=300`、random offset 0。`nsswitch.conf` 的 shadow 移除 `nis`。
- `/etc/hosts` 有 `140.126.24.16 lshc`，TSRI 換 IP 時四台都要改。
- 代價：群組或帳號變更後，各台要執行 `sss_cache -E` 才會立即生效。
- RPC 111 可達仍須查 ypserv `100004`。增刪 NIS 帳號或群組，要在 master 重建 maps。密碼更新有另外的 pwupdate 路徑。
- 驗證改用 `getent ahostsv4 lshc`。`getent hosts lshc` 會先查 IPv6 再落到 NIS。
- 離線模擬（mazu 實測）：用 nft 丟棄 zeus NIS port 的 TCP PSH 與 UDP 回應（當時為 111、1011，先以 `rpcinfo -p` 核對），以 `systemd-run --on-active` 自動解除。離線後登入 0.3–1 秒，但故障初期及每次重試仍可能等約 60 秒。`pam_initgroups_scheme=never` 無改善。消除這段需要 NIS slave。其他三台未模擬，密碼登入未測。
- 模擬會讓 Dashboard 與同機登入逾時，先通知。
- 停 ypbind 只能快速 UNAVAIL，且反覆啟停可能耗盡 512–1023 來源埠，報 `bindresvport: Address already in use`。要等認證流量安靜且 TIME_WAIT 消退後，再啟一次 ypbind、確認綁定，才啟動依賴的服務。

## 2026-11-19 離線快取與 DROP 測試

- 當日五台 client（四台 GPU 加 utux）改由 SSSD 查 NIS。Zeus 保持 NIS-only master。utux 有 SSSD identity gate，不能外推為同一 PAM 密碼修補。
- SSSD proxy/NIS 呼叫同步 libnsl RPC，底層可單次等 25 秒及重試，收到 UNAVAIL 才轉 offline。兩秒 offline retry 是恢復週期，不能保證首次 RPC 的上限。NSS 先走 nis 時，本機帳號也可能卡在補充群組。
- `offline_credentials_expiration = 7`、`cached_auth_timeout = 604800`。後者使 ypbind 返回 PAM_AUTH_ERR 時仍能用先前驗過的 password；在線時也可能接受舊快取。
- 需要立即撤銷時，逐台執行 `sss_cache -u <user>` 失效帳戶快取，並實際驗證舊密碼被拒絕。
- Auth/account 的 primary block 需有 pam_sss，本機用 pam_unix fallback。SSSD 不接 password change。
- 驗離線公鑰前，先以 SSSD 限定 lookup 暖 identity，再用 `sssctl user-show` 確認。
- 測離線時保留本機管理連線和備份。對 Zeus LAN／公網 endpoint 做 DROP 並查計數，測未暖、已暖、過期帳號和新 SSH/sudo。解除後確認 `ypwhich` 與即時線上資料。
- 11/19 部署時在 `/etc/sssd/conf.d/90-dvlab-nis-retry.conf` 的 `[domain/dvlab-nis]` 設 `offline_timeout=2`、`offline_timeout_max=2`、`offline_timeout_random_offset=0`，解除 DROP 後很快回到線上。12/21 已改為上方的現行值。
- SSSD 套件可自行設 complain。保留 AppArmor enforce；local profile 要先在單台驗 compile/restart、新登入和延遲 denial。
- 早期的本機 policy 記錄在 `/etc/apparmor.d/local/usr.sbin.sssd`，範圍包括 SSSD PID、專用 NSS PAM stack、`/etc/login.defs` 和網卡 type；未覆蓋套件公用 conffile。
- 11/19 各機備份有 `/var/backups/dvlab-nss-<timestamp>/restore`，先確認部署時間和 config 差異。
- utux 的 Docker socket `216/GROUP` 曾來自 NIS-only group。local root group 建 socket 後，以 numeric GID 恢復，並核對 owner/mode 和 `/_ping`。中央 GID 改動需同步。

## 2026-11-22 NIS 密碼登入失敗：SSSD proxy_child、PAM 與 AppArmor

- 早先的 systemd drop-in 設定 `SSS_NSS_USE_MEMCACHE=NO` 已移除，改用下列 SSSD 設定。
- Zeus 用 `MERGE_PASSWD=true`，NIS 密碼雜湊在 `passwd.byname`。client 的 passwd 順序改為 `files sss systemd` 後，SSSD 線上驗證無法取得 NIS 雜湊；原有快取仍可能驗過舊密碼。
- 只停用 NSS passwd 記憶體快取（`/etc/sssd/conf.d/20-no-passwd-memcache.conf` 的 `[nss]`、`memcache_size_passwd = 0`）不足以修登入，四台登入仍失敗。AppArmor 會擋 `proxy_child` 執行 `/usr/sbin/unix_chkpwd`，也拒絕 `loginuid` 讀取。
- 根因：SSSD 2.12.0 的 `proxy_child` 啟動時呼叫 `clearenv()`，且以 `allow_sss_loop=true` 初始化，沒有補設 `_SSS_LOOPS=NO`。空環境下讀到的雜湊是 `x`；補上 `_SSS_LOOPS=NO` 後，才取得和 NIS 一致的雜湊。這是在 valkyrie 用相同 AppArmor profile 與 sssd UID/GID 驗證的結果。未見 NIS 拒絕紀錄。
- 若要單獨查 NIS，用 `getent -s` 指定 passwd 資料庫和 nis 服務（以冒號連接）。`getent -s nis` 也會覆寫 hosts 查詢，可能誤報 RPC Unknown host。比較前先在主機端遮蔽雜湊，見 [[nis-account-query-safety]]。
- valkyrie 曾試過把獨立的 NSS 設定用 `BindReadOnlyPaths` 套給 SSSD，但 AppArmor 在該 mount namespace 拒絕 `/run/systemd/notify` 等 socket 存取，已回滾。
- 正式部署（valkyrie、athena、cthulhu、mazu）：保留 `files sss systemd nis` 與 passwd 記憶體快取停用設定。`/etc/sssd/conf.d/30-dvlab-nis-pam.conf` 在 `[domain/dvlab-nis]` 指定 `proxy_pam_target = sssd-dvlab-nis`。`/etc/pam.d/sssd-dvlab-nis` 在 auth 和 account 都先呼叫 `pam_dvlab_nis_nss.so`，再 include 套件原有的 `sssd-shadowutils`。模組只在專用 PAM service 設 `_SSS_LOOPS=NO`，密碼仍由原有的 `pam_unix` 驗證。
- 模組位於 `/usr/lib/x86_64-linux-gnu/security/pam_dvlab_nis_nss.so`，C 原始碼在各 client 的 `/usr/local/src/dvlab-nis/pam_dvlab_nis_nss.c`。AppArmor 維持 enforce；`/etc/apparmor.d/local/usr.sbin.sssd` 只新增 `/etc/pam.d/sssd-dvlab-nis r,`。
- 重新部署時，先載入專用 PAM 檔的讀取規則，再切換 SSSD PAM target 並重啟。回滾時，先撤掉 target override 並重啟，再移除專用檔案和規則。
- 既有的七天認證快取政策保留。在新密碼首次驗證成功前，舊快取密碼仍可能依原政策被接受。本輪未測 NIS 離線行為。尚無同學本人重新登入的紀錄，`New Server Setup(private)` 仍暫停更新。

原始碼參考：[proxy_child](https://github.com/SSSD/sssd/blob/2.12.0/src/providers/proxy/proxy_child.c#L485-L537)、[server_setup](https://github.com/SSSD/sssd/blob/2.12.0/src/util/server.c#L456-L518)。
