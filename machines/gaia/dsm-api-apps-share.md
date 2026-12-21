---
title: Gaia DSM Web API 與 apps NFS share
scope: machines/gaia
machine: gaia
status: active
created: 2026-09-11
updated: 2026-12-21
tags:
  - synology
  - dsm
  - nfs
  - apps
  - webapi
---

## DSM 更新與 NFS 復原

2026-11-28 在 Gaia（DS1821+）控制台手動升級，實際開機版本依序為 7.2.1-69057 Update 13 → Update 14 → 7.3.2-86009 Update 6 → **7.4.1-90080 Update 2**。日後依機型與當時的 build 重查官方路徑。完整 PAT 安裝後的 Update 編號可能高於下載檔標示；每次重新登入 Info Center 核對版本，已達指定版本即可結束安裝。[官方升級路徑](https://www.synology.com/api/support/findUpgradeSteps?from_ver=69057&to_ver=90080&product=DS1821%2B)

DSM 管理頁可登入時，Linux 客戶端可能仍在恢復 NFS。每階段從 Storage Manager 核對集區、Volume 和各硬碟，再從每台用戶端實讀兩個 export，檢查此次開機前後的 NFS I/O 與鎖回收錯誤。DSM 更新過程中曾有硬碟回報系統分割區異常；下次開機後重查八顆硬碟與 SMART 均正常。NFSv4.1 風暴的辨識與驗證見 [[machines/cthulhu/nfs-test-stateid-storm]]。

# 結果

- 2026-09 在 DSM 7.2.1 測得的 Gaia 管理面是 DSM Web API，不是 SSH。LAN `192.168.1.200` 的 22/23 與常見替代 SSH port 皆為 connection refused；`:5000` / `:5001` 可連。
- 登入用 `SYNO.API.Auth` version 6、`account=dvlab`、`session=Core`、`format=sid`。自動登入從憑證庫注入帳密。
- 瀏覽器 cookie `_SSID` 不是已登入 SID；`SYNO.Core.Desktop.Initdata` 會回 `isLogined=false`。必須重新 login。
- 2026-09-11 已建立獨立 share `apps`，File Station `real_path` 為 `/volume1/apps`。隱藏網路芳鄰、關閉資源回收筒。NFS 規則只加在這個 share：五台 LAN `.201` `.202` `.203` `.204` `.207`，`rw`、`root_squash=root`（DSM「No mapping」）、`sys`、`crossmnt=true`。客戶端路徑：`192.168.1.200:/volume1/apps`。
- 沒有改全域 NFS 服務，也沒有寫 `nfs-home` 規則。`showmount -e` 同時列出 `/volume1/apps`（五台）與 `/volume1/nfs-home`（原六台，含既有 `.206`）。
- 新建 share 的 File Station POSIX 是 `777` 且開著 DSM 預設 ACL。Mazu 以 NFSv4 掛上後，`ls` 仍可能顯示 `drwxrwxrwx`，但 `stat` 是 `000`、`getfacl` 是 `user::--- / group::--- / other::---`，一般使用者 `ls`/`touch` 會 `Permission denied`。這不是 export 漏 IP，也不是 `nfs-home` 問題。
- 在 Mazu 對掛載點 `sudo chmod 755 /apps`（NFS 規則為 No mapping）會把 POSIX 與 ACL 一併修成 `755` / `user::rwx,group::r-x,other::r-x`。之後其他人可進可讀，寫入要用 sudo。不要為了這件事改 `nfs-home`。
- 2026-09-12 核對：`apps` 的 `unite_permission` 本來就是 `false`（進階共用權限未開），不是 empty-deny 的原因。empty-deny 是新建 share 預設 Windows ACL 在 NFSv4 客戶端對應成 `user::---`。`chmod` 之後 File Station `perm.is_acl_mode` 變 `false`（inode UNIX）；`SYNO.Core.ACL` `get` 會回 `403`。
- DSM 7.2.1 的 `SYNO.Core.Share` `set` 接受 `shareinfo.is_aclmode=false` 並回 success，但後續 `get` 仍是 `true`。沒有可用的 `convert` / Convert-to-UNIX API。GUI 只有 Action → Convert to Windows ACL（反向，不要按）。share 層 `is_aclmode` 維持 `true` 與 `nfs-home` 相同；不要為了關這個旗標重建 share 或改 `nfs-home`。
- `chmod` 之後在 NFS 新建的檔案 `getfacl` 會跟 POSIX 一致（例如 `644` → `user::rw-`），不會再 empty-deny。

# 實作要點

- 建立 share：HTTPS `SYNO.Core.Share` `create`，`name` 與 `shareinfo` 用 JSON。此版 DSM 的 `validate_set` 可能回 3300，但 `create` 仍可成功；以後續 `get` / File Station / `showmount` 為準。
- NFS 規則：`SYNO.Core.FileServ.NFS.SharePrivilege` `load` 讀、`save` 整份 `rule` 列表覆寫。只對目標 `share_name` 呼叫 `save`。
- `root_squash=root` 對應 GUI「No mapping」，與現役 `nfs-home` 相同；不要改成 all-squash。
- 不要用 `192.168.1.201/29` 當 apps 匯出：會把 NAS `.200` 與未列入的 `.205`/`.206` 一併納入。
- 2026-12-21（DSM 7.4.1）：`nfs-home` 七筆規則中 utux 的 `.54` 換成 `.205`（現為 `.201`–`.207` 扣掉沒有列入的 `.200`，即 `.201` `.202` `.203` `.204` `.205` `.206` `.207`）。`SharePrivilege` `load`/`save` version 1 格式不變（`share_name` + `rule`），整份覆寫後重新 load 比對一致。
