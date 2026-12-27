---
title: Synology 新建 share 以 NFS 掛載後 Permission denied（預設 ACL）
scope: tools/synology
status: active
updated: 2026-12-28
tags: [synology, dsm, share, acl, nfs, 權限]
---

# 新建 share 以 NFS 掛載後 Permission denied

## 症狀

File Station 顯示新 share 的 POSIX 是 `777`。Linux 以 NFSv4 掛上後，`ls` 可能仍顯示 `drwxrwxrwx`，但 `stat` 是 `000`、`getfacl` 是 `user::--- / group::--- / other::---`，一般使用者 `ls`／`touch` 都 `Permission denied`。

## 原因

新 share 的預設 Windows ACL 在 NFSv4 用戶端對應成 `user::---`。不是 export 漏了 IP，不必改 NFS 規則；`unite_permission` 為 `false`（進階共用權限未開）時也不是它造成。

## 修法

- 在用戶端對掛載點執行 `sudo chmod 755 <mountpoint>`，POSIX 與 ACL 一併變成 `user::rwx,group::r-x,other::r-x`。只需在一台做一次。
- 之後 File Station 的 `perm.is_acl_mode` 變 `false`，`SYNO.Core.ACL` `get` 回 `403`，屬正常。在 NFS 新建的檔案，`getfacl` 會跟 POSIX 一致（例如 `644` → `user::rw-`）。
- 無效做法（DSM 7.2.1）：`SYNO.Core.Share` `set` 接受 `shareinfo.is_aclmode=false` 並回 success，但 `get` 仍是 `true`。沒有可用的 Convert-to-UNIX API。GUI 只有反向的 Action → Convert to Windows ACL，不要按。share 層 `is_aclmode` 維持 `true` 不影響使用。

## 用 Web API 建 share

`SYNO.Core.Share` `create` 的 `name` 與 `shareinfo` 用 JSON。`validate_set` 可能回 `3300`，但 `create` 仍可成功，以後續 `get`、File Station 或 `showmount` 為準。登入與 NFS 規則見 [DSM Web API](dsm-webapi-login-and-nfs-rules.md)。

私人細節：用 `qmd.sh --private` 搜尋「DSM」。
