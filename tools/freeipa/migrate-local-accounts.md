---
title: "本機帳號遷入 FreeIPA 的坑"
scope: tools/freeipa
status: active
updated: 2026-12-28
---

# 本機帳號遷入 FreeIPA 的坑

- **保留原密碼遷移。** `ipa config-mod --enable-migration=TRUE`，用 root 的 ldapi `ldapadd` 一次建好整筆（含 `userPassword: {CRYPT}$6$…`，由 stdin 送）。先建再改雜湊會報 `Pre-Encoded passwords are not valid`；`ipa --setattr` 會讓雜湊進 argv。直接寫 LDAP 可保留大寫帳號名，`ipa user-add` 會轉小寫。
- **密碼對卻登不進去，sssd 報 `4 (System error)`、KDC 記 `PAC_MISSING`（uid 不在 IPA ID range 內，沒有 SID）。** 建帳號時可直接寫 `ipantuserattrs` 與 SID，RID = 該 range 的 base RID + uid − base uid。
- 遷移模式要開到每個帳號都用密碼登入過一次（LDAP 出現 `krbPrincipalKey`）才能關。
- **改了密碼，另一台還是舊密碼。** 主機上留著同名本機帳號時本機優先，`passwd` 只改本機。用 `getent -s files passwd <user>` 和 `getent -s sss passwd <user>` 分辨。切換前比對 uid、群組、家目錄、雜湊，保留可還原的方式；不要用 `userdel`，它會連帶刪掉 subuid 和附加群組。
- 切換後以 IPA 為唯一來源，不要再用 `useradd`、`usermod`、`chpasswd`。核准與撤銷權限的腳本也要改成改 IPA；只改本機群組檔不影響其他主機，撤銷會不完整。改完在每台用 `id <user>` 核對。
- **改了 IPA 群組，重新登入仍是舊群組。** 使用者還有開著的 session 時，SSSD 預設不重讀群組，最久約 90 分鐘才更新，撤銷權限時尤其要注意。可能要改 `sssd.conf` 的 `pam_initgroups_scheme` 並重啟 SSSD（未驗證）。
- 密碼政策可能讓遷入帳號到期；用 `ipa pwpolicy-show --user=<user>` 查，需要時用群組政策。IPA 預設也限制短時間內再次改密碼。
- IPA 群組名稱會轉小寫；要對應本機 GID 時明確指定 GID。
- 數字開頭的帳號名稱實測可用，不必自造前綴。能登入不代表讀得到受限檔案，要以該帳號核 `id` 並實際讀取。
- master 上 root 可用 `ipa -e in_server=True <指令>`，不需要 admin ticket。
- **`ipa` 指令報 `Service Unavailable`、httpd 記 `Too many failed logins`。** 先查是不是 `admin` 因密碼猜測被暫時鎖定，服務本身可能正常。
- `ipa-server-install` 在 umask 077 會失敗，用 0022；不要把 admin password 放在 `ipa-client-install` 的 argv。
私人細節：用 `qmd.sh --private` 搜尋「FreeIPA」。
