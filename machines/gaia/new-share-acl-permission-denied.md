---
title: Gaia 新建 share 與 NFS 掛載後的 Permission denied
scope: machines/gaia
machine: gaia
status: active
updated: 2026-12-27
tags: [synology, dsm, share, acl, nfs, apps, 權限]
---

## 建立 share

- 建立 share：HTTPS 呼叫 `SYNO.Core.Share` `create`，`name` 與 `shareinfo` 用 JSON。此版 DSM 的 `validate_set` 可能回 `3300`，但 `create` 仍可成功，以後續 `get` / File Station / `showmount` 為準。
- 建立獨立 share `apps`，File Station `real_path` 為 `/volume1/apps`。隱藏網路芳鄰、關閉資源回收筒。
- 接著加 NFS 規則，見 [[machines/gaia/dsm-api-apps-share]]。

## 預設 ACL 讓一般使用者無法存取

- 新建 share 的 File Station POSIX 是 `777`，並開著 DSM 預設 ACL。Mazu 以 NFSv4 掛上後，`ls` 可能仍顯示 `drwxrwxrwx`，但 `stat` 是 `000`、`getfacl` 是 `user::--- / group::--- / other::---`，一般使用者 `ls`/`touch` 會 `Permission denied`。
- 這不是 export 漏 IP，不要為此改 `nfs-home`。
- 原因：新 share 的預設 Windows ACL 在 NFSv4 客戶端對應成 `user::---`。`unite_permission` 是 `false`（進階共用權限未開），所以不是它造成。
- 修法：在 Mazu 對掛載點執行 `sudo chmod 755 /apps`（NFS 規則為 No mapping）。這會把 POSIX 與 ACL 一併修成 `755` / `user::rwx,group::r-x,other::r-x`。之後其他人可進可讀，寫入要用 sudo。
- `chmod` 之後，File Station 的 `perm.is_acl_mode` 變 `false`（inode UNIX），`SYNO.Core.ACL` `get` 回 `403`。之後在 NFS 新建的檔案，`getfacl` 會跟 POSIX 一致（例如 `644` → `user::rw-`），不會再 empty-deny。
- 無效做法：DSM 7.2.1 的 `SYNO.Core.Share` `set` 接受 `shareinfo.is_aclmode=false` 並回 success，但之後 `get` 仍是 `true`。沒有可用的 `convert` / Convert-to-UNIX API。GUI 只有 Action → Convert to Windows ACL（反向，不要按）。share 層 `is_aclmode` 維持 `true`，與 `nfs-home` 相同，不必處理。
