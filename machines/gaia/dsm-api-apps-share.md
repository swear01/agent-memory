---
title: Gaia DSM Web API 與 apps NFS share
scope: machines/gaia
machine: gaia
status: active
created: 2026-09-11
updated: 2026-12-27
tags:
  - synology
  - dsm
  - nfs
  - apps
  - webapi
---

## DSM 升級與 NFS 復原

Gaia（DS1821+）目前是 DSM 7.4.1-90080 Update 2。升級路徑依機型與當時的 build 重查[官方升級路徑](https://www.synology.com/api/support/findUpgradeSteps?from_ver=69057&to_ver=90080&product=DS1821%2B)。完整 PAT 安裝後的 Update 編號可能高於下載檔標示，所以每次重新登入 Info Center 核對版本，已達指定版本即可結束安裝。

DSM 管理頁可登入時，Linux 客戶端可能仍在恢復 NFS。每個階段先從 Storage Manager 核對集區、Volume 和各硬碟，再從每台客戶端實讀兩個 export，並比較重開機前後的 NFS I/O 與鎖回收錯誤。NFSv4.1 風暴的辨識與驗證見 [[machines/cthulhu/nfs-test-stateid-storm]]。

## 管理面與登入

- Gaia 的管理面是 DSM Web API，不是 SSH。LAN `192.168.1.200` 的 22、23 與常見替代 SSH port 都是 connection refused；`:5000` / `:5001` 可連。
- 登入用 `SYNO.API.Auth` version 6、`account=dvlab`、`session=Core`、`format=sid`。自動登入從憑證庫注入帳密。
- DSM 7.4.1 上把 SID 放在 `_sid` 參數，後續呼叫會回 `119`。改用 `format=cookie` 加 `enable_syno_token=yes` 登入，之後以名為 `id` 的 cookie 帶 SID，並加上 DSM 的 CSRF 標頭。
- 支援單要用 DSM 內登入的 Synology 帳號送出，送出前先確認那個帳號是誰的。
- 瀏覽器 cookie `_SSID` 不是已登入 SID。`SYNO.Core.Desktop.Initdata` 回 `isLogined=false` 時必須重新 login。

## apps share 與 NFS 規則

- 建立獨立 share `apps`，File Station `real_path` 為 `/volume1/apps`。隱藏網路芳鄰、關閉資源回收筒。
- NFS 規則只加在這個 share：LAN `.201` `.202` `.203` `.204` `.205` `.207` 六台，`rw`、`root_squash=root`（DSM「No mapping」）、`sys`、`crossmnt=true`。客戶端路徑：`192.168.1.200:/volume1/apps`。
- 不要改全域 NFS 服務，為 `apps` 加規則時也不要寫 `nfs-home`。用 `showmount -e` 核對：`/volume1/apps` 只有這六台，`/volume1/nfs-home` 仍保留既有的 `.206`。

## 權限陷阱：新 share 的 ACL 讓一般使用者無法存取

- 新建 share 的 File Station POSIX 是 `777`，並開著 DSM 預設 ACL。Mazu 以 NFSv4 掛上後，`ls` 可能仍顯示 `drwxrwxrwx`，但 `stat` 是 `000`、`getfacl` 是 `user::--- / group::--- / other::---`，一般使用者 `ls`/`touch` 會 `Permission denied`。
- 這不是 export 漏 IP，不要為此改 `nfs-home`。
- 原因：新 share 的預設 Windows ACL 在 NFSv4 客戶端對應成 `user::---`。`unite_permission` 是 `false`（進階共用權限未開），所以不是它造成。
- 修法：在 Mazu 對掛載點執行 `sudo chmod 755 /apps`（NFS 規則為 No mapping）。這會把 POSIX 與 ACL 一併修成 `755` / `user::rwx,group::r-x,other::r-x`。之後其他人可進可讀，寫入要用 sudo。
- `chmod` 之後，File Station 的 `perm.is_acl_mode` 變 `false`（inode UNIX），`SYNO.Core.ACL` `get` 回 `403`。之後在 NFS 新建的檔案，`getfacl` 會跟 POSIX 一致（例如 `644` → `user::rw-`），不會再 empty-deny。
- 無效做法：DSM 7.2.1 的 `SYNO.Core.Share` `set` 接受 `shareinfo.is_aclmode=false` 並回 success，但之後 `get` 仍是 `true`。沒有可用的 `convert` / Convert-to-UNIX API。GUI 只有 Action → Convert to Windows ACL（反向，不要按）。share 層 `is_aclmode` 維持 `true`，與 `nfs-home` 相同，不必處理。

## 實作要點

- 建立 share：HTTPS 呼叫 `SYNO.Core.Share` `create`，`name` 與 `shareinfo` 用 JSON。此版 DSM 的 `validate_set` 可能回 `3300`，但 `create` 仍可成功，以後續 `get` / File Station / `showmount` 為準。
- NFS 規則：`SYNO.Core.FileServ.NFS.SharePrivilege` `load` 讀取，`save` 整份 `rule` 列表覆寫。只對目標 `share_name` 呼叫 `save`。版本 1 格式（`share_name` + `rule`，兩者都用 JSON 編碼）。以 load 的原物件增刪或排序，不要用範本重建，否則會洗掉個別差異；先留備份，存後重新 load 逐欄比對，不符就存回。
- `root_squash=root` 對應 GUI「No mapping」，與現役 `nfs-home` 相同；不要改成 all-squash。
- 不要用 `192.168.1.201/29` 當 apps 匯出：會把 NAS `.200` 與未列入的 `.206` 一併納入。
- 只有 Mac 有 `vault`。Mac 不在實驗室網路時，可經現有 SSH alias 轉送 DSM，做法見 [[tools/ssh/port-forward-controlpersist-leak]]。送密碼前，先和實驗室主機上取得的 TLS SHA-256 指紋比對。
- `nfs-home` 規則為 `.201`–`.207` 共七條，只有 `.201` 有 `kerberos_integrity=true`，覆寫時要保留。
- 使用中 `save` 規則不需重啟 NFS；六台客戶端連續讀寫監看時沒有錯誤或停頓。改 `nfs-home` 仍先開監看，並避開主機重開期間。
