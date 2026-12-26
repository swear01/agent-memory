---
title: Gaia DSM Web API 登入與 NFS 規則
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

相關：升級見 [[machines/gaia/dsm-upgrade-nfs-recovery]]；新建 share 或掛載後 `Permission denied` 見 [[machines/gaia/new-share-acl-permission-denied]]。

## 管理面與登入

- Gaia 的管理面是 DSM Web API，不是 SSH。LAN `192.168.1.200` 的 22、23 與常見替代 SSH port 都是 connection refused；`:5000` / `:5001` 可連。
- 登入用 `SYNO.API.Auth` version 6、`account=dvlab`、`session=Core`、`format=cookie`、`enable_syno_token=yes`，帳密從憑證庫注入。之後以名為 `id` 的 cookie 帶 SID，並加上 `X-SYNO-TOKEN` 標頭。改用 `format=sid` 加 `_sid` 參數時，DSM 7.4.1 的後續呼叫會回 `119`。
- 支援單要用 DSM 內登入的 Synology 帳號送出，送出前先確認那個帳號是誰的。
- 瀏覽器 cookie `_SSID` 不是已登入 SID。`SYNO.Core.Desktop.Initdata` 回 `isLogined=false` 時必須重新 login。

## 規則現況

- `apps` 規則：LAN `.201` `.202` `.203` `.204` `.205` `.207` 六台，`rw`、`root_squash=root`（DSM「No mapping」）、`sys`、`crossmnt=true`。客戶端路徑：`192.168.1.200:/volume1/apps`。
- 不要改全域 NFS 服務，為 `apps` 加規則時也不要寫 `nfs-home`。用 `showmount -e` 核對：`/volume1/apps` 只有這六台，`/volume1/nfs-home` 仍保留既有的 `.206`。
- `nfs-home` 規則為 `.201`–`.207` 共七條，只有 `.201` 有 `kerberos_integrity=true`，覆寫時要保留。

## 修改規則

- NFS 規則：`SYNO.Core.FileServ.NFS.SharePrivilege` `load` 讀取，`save` 整份 `rule` 列表覆寫。只對目標 `share_name` 呼叫 `save`。版本 1 格式（`share_name` + `rule`，兩者都用 JSON 編碼）。以 load 的原物件增刪或排序，不要用範本重建，否則會洗掉個別差異；先留備份，存後重新 load 逐欄比對，不符就存回。
- `root_squash=root` 對應 GUI「No mapping」，與現役 `nfs-home` 相同；不要改成 all-squash。
- 不要用 `192.168.1.201/29` 當 apps 匯出：會把 NAS `.200` 與未列入的 `.206` 一併納入。
- 只有 Mac 有 `vault`。Mac 不在實驗室網路時，可經現有 SSH alias 轉送 DSM，做法見 [[tools/ssh/port-forward-controlpersist-leak]]。送密碼前，先和實驗室主機上取得的 TLS SHA-256 指紋比對。
- 使用中 `save` 規則不需重啟 NFS；六台客戶端連續讀寫監看時沒有錯誤或停頓。改 `nfs-home` 仍先開監看，並避開主機重開期間。
