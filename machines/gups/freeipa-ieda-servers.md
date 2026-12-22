---
title: "ieda1/ieda2 lab servers: FreeIPA, network, hardening"
scope: machines/gups
machine: gups
status: active
updated: 2026-12-23
---

# GUPS ieda1／ieda2：FreeIPA、NFS 和管理登入

- ieda1 是 FreeIPA master、ieda2 是 client，realm `GUPS.NTU.EDU.TW`。這套 FreeIPA 未整合 DNS，私網身份用 LAN hosts entries；公網 DNS 與本機 hosts 分著看。IPA ports 只在 firewalld internal LAN zone，公網維持已核准 SSH 路徑。登入卡住先看 fail2ban、SSH 和 identity resolver，不能光看 gateway ping。
- ieda1 的 `/home` 透過 NFSv4 供 ieda2 LAN 使用，對應 export 限 ieda2、`root_squash`，NFS 防火牆只開 internal。ieda2 由 `/etc/auto.master.d/home.autofs`／`/etc/auto.home` 掛各帳號，SELinux `use_nfs_home_dirs` 開啟。區分 live NFS home 與舊本機合併備份，別當成兩份現役資料。NFS root_squash 下，root 不等於可讀 PDK；以授權帳號、group 與 actual file access 核對。
- ieda1 的舊本機帳號只有遷入 IPA 的才能登入 ieda2，用 `getent -s sss passwd <user>` 確認。IPA group `pdk_approved` 會小寫，GID 1024 是對應本機 `PDK_approved`；建立帳號與授 PDK 或 sudo 要分開驗。NDA 保護以 live 身分與群組為準，不擴大共享。LAN 隔離時 root/local account、系統磁碟和 SSSD lookup 可以仍正常，NFS 帳號的 home/access 仍因掛載重試延遲。
- **把本機帳號連同原密碼遷進 IPA。** 開 `ipa config-mod --enable-migration=TRUE`，用 root 的 ldapi `ldapadd` 一次建好整筆（含 `userPassword: {CRYPT}$6$…`，由 stdin 送）。先建再改雜湊會報 `Pre-Encoded passwords are not valid`；`ipa --setattr` 會讓雜湊進 argv。直接寫 LDAP 可保留大寫帳號名，`ipa user-add` 會轉小寫。
- **遷入後密碼對卻登不進去，sssd 報 `4 (System error)`、KDC 記 `PAC_MISSING`。** uid 不在 IPA ID range 時不會產生 SID。現有 range `legacy_local_users` 涵蓋 uid 1000–1999；建帳號時同時寫 `ipantuserattrs` 和 SID，RID = 300000 + uid − 1000。用已知密碼的暫時帳號實際 SSH 到 ieda2 驗證，再刪掉。
- 遷移模式要開到每個人都在 ieda2 登入過一次，因為第一次登入才會產生 Kerberos key，並開始 90 天密碼效期。ieda1 仍先用本機密碼，兩邊之後改密碼不會同步。
- **`ipa` 指令報 `Service Unavailable`、httpd 記 `Too many failed logins`。** 先查是不是外部對 ieda2 SSH 猜 `admin` 密碼，把 IPA admin 鎖住 10 分鐘；服務本身可能正常。
- `ipa-server-install` 曾在 umask 077 失敗，既有安裝要求 0022；不要把 admin password 放在 `ipa-client-install` argv。帳號建立只走受保護的管理入口和核准流程。寄送前可用原有 script 的 `--preview` 驗不會寄信，真實寄送需按使用者授權，憑證用保管庫與私有交接資料。
- ieda1 和 ieda2 的 TSRI license 為遠端 `lshc/lstn/lstc`；登錄的 public IP 必須符合當期 TSRI 規則。曾要求 PTR 結尾 `edu.tw` 且 A 正解回同一 IP。獨立 resolver 交叉查 A/PTR；DNS 並非 GUPS 自管 zone，依計中官方申請入口辦理。
- IPA online data 備份從 ieda1 到 ieda2 的受控位置，時間與 `ipa-backup` scope 查 cron，並另驗還原。Journald 持久化不保證日誌一直可寫；若學生同步登入失敗但 `systemctl` 顯示 SSSD active，照 [記憶體壓力與 SSSD worker](sssd-login-memory-protect.md) 查實際 worker、domain 與 `id`。
