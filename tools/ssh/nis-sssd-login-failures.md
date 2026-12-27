---
title: "NIS 與 SSSD 登入失敗：離線快取、NSS/PAM 與 NIS master 無回應"
scope: tools/ssh
status: active
updated: 2026-12-28
---

# NIS 與 SSSD 登入失敗：離線快取、NSS/PAM 與 NIS master 無回應

## NIS master 接受連線但不回話
- 症狀：client 卡死但 TCP 仍可建立；`id`、`sudo`、SSH 登入等數十秒；依賴帳號解析的服務跟著出怪錯（例如找不到 socket 或 license server）。先測 SSH banner 與 `ypwhich`。
- 原因：`sssd_be` 單執行緒卡在 libnsl 時被 watchdog 反覆終止；`offline_timeout` 太短讓它一離線就回去重試；`shadow: files systemd nis sss` 讓 `pam_systemd` 的 `getspnam` 繞過 SSSD 直接等 NIS（gdb backtrace 證實）。
- 做法：`[domain/<name>]` 設 `timeout=30`、`entry_cache_timeout=86400`、`offline_timeout=60`、`offline_timeout_max=300`、random offset 0；`nsswitch.conf` 的 shadow 移除 `nis`。
- 代價：群組或帳號變更後各台要 `sss_cache -E` 才立即生效。
- 故障初期與每次重試仍可能等約 60 秒；消除需要 NIS slave。`pam_initgroups_scheme=never` 沒有改善。
- 驗證主機名稱解析用 `getent ahostsv4 <host>`；`getent hosts <host>` 會先查 IPv6 再落到 NIS，因此跟著卡住。
- 反覆啟停 ypbind 可能耗盡 512–1023 來源埠，報 `bindresvport: Address already in use`；等流量安靜、TIME_WAIT 消退再啟一次，確認綁定後才啟動依賴服務。
- 日誌大量出現 `yp_bind … Unable to receive` 時，先看是哪個程序記的。`/etc/yp.conf` 若用公網 IP 指向同一內網的 master，改成內網 IP 後，一般程序的錯誤幾乎全部消失。剩下來自 `systemd-logind` 的不影響登入：Ubuntu 限制它使用網路，直接查 NIS 失敗後由 SSSD 回答，通常不值得為此放寬限制。

## 離線快取
- SSSD proxy/NIS 呼叫同步 libnsl RPC，單次可等 25 秒並重試，收到 UNAVAIL 才轉 offline。NSS 先走 nis 時本機帳號也可能卡在補充群組。
- 有 `offline_credentials_expiration` / `cached_auth_timeout` 時，舊密碼在快取期內仍可能被接受。撤銷要逐台 `sss_cache -u <user>` 並實測舊密碼被拒。
- Auth/account 的 primary block 需有 pam_sss，本機帳號用 pam_unix fallback。
- 測離線時保留本機管理連線和備份（驗離線公鑰登入前，先以 SSSD 查一次該帳號，再用 `sssctl user-show` 確認已有快取），DROP 規則設自動解除（`systemd-run --on-active`），並先通知使用者。

## SSSD proxy_child 讓 NIS 密碼登入失敗（SSSD 2.12.0）
- 條件：`MERGE_PASSWD=true`（雜湊在 `passwd.byname`），passwd 順序 `files sss systemd` 後線上驗證拿不到雜湊；AppArmor log 顯示擋 `proxy_child` 執行 `/usr/sbin/unix_chkpwd`、讀 `loginuid`。
- 根因：`proxy_child` 啟動時 `clearenv()`，以 `allow_sss_loop=true` 初始化且沒補 `_SSS_LOOPS=NO`，讀到的雜湊是 `x`。
- 只停用 NSS passwd 記憶體快取（`memcache_size_passwd = 0`）不夠。
- 修法：保留 `files sss systemd nis`，`proxy_pam_target` 指到專用 PAM service，在 auth/account 先用小型 PAM 模組只為該 service 設 `_SSS_LOOPS=NO`，再 include 原本的 `sssd-shadowutils`。AppArmor 維持 enforce，local profile 只加該 PAM 檔的讀取規則。先載入規則再切換 target；回滾順序相反。
- 用 `BindReadOnlyPaths` 給 SSSD 另一份 NSS 設定會被 AppArmor 在該 mount namespace 拒絕 `/run/systemd/notify`。
- 單獨查 NIS 用 `getent -s` 加 `<資料庫>:nis`（資料庫填 passwd）；`getent -s nis` 會連 hosts 也改走 NIS，誤報 RPC Unknown host。比較前先在主機端遮蔽雜湊。

原始碼：[proxy_child](https://github.com/SSSD/sssd/blob/2.12.0/src/providers/proxy/proxy_child.c#L485-L537)、[server_setup](https://github.com/SSSD/sssd/blob/2.12.0/src/util/server.c#L456-L518)。

## 其他
- systemd socket 報 `216/GROUP` 可能是依賴只存在 NIS 的群組；改用本機群組或 numeric GID 後核對 owner/mode。

私人細節：用 `qmd.sh --private` 搜尋「NIS SSSD」。
