---
title: "Synology DSM Web API：登入與 NFS 規則修改"
scope: tools/synology
status: active
updated: 2026-12-28
---

# Synology DSM Web API：登入與 NFS 規則修改

## 登入
- `SYNO.API.Auth` version 6，`session=Core`、`format=cookie`、`enable_syno_token=yes`。之後以名為 `id` 的 cookie 帶 SID，加 `X-SYNO-TOKEN` 標頭。
- DSM 7.4.1 改用 `format=sid` 加 `_sid` 參數時，後續呼叫回 `119`。
- 瀏覽器 cookie `_SSID` 不是已登入 SID。`SYNO.Core.Desktop.Initdata` 回 `isLogined=false` 就要重新 login。

## NFS 規則
- `SYNO.Core.FileServ.NFS.SharePrivilege`：`load` 讀取，`save` 以整份 `rule` 列表**覆寫**。版本 1 格式為 `share_name` + `rule`，兩者都 JSON 編碼。
- 以 load 的原物件增刪排序，不要用範本重建，否則洗掉個別差異（例如 `kerberos_integrity`）。先備份，存後重新 load 逐欄比對，不符就存回。
- `root_squash=root` 對應 GUI 的「No mapping」。
- 使用中 `save` 規則不需重啟 NFS：曾在多台客戶端連續讀寫時存檔，沒有錯誤或停頓。改家目錄這類關鍵 share 仍先開監看，並避開主機重開期間。

私人細節：用 `qmd.sh --private` 搜尋「DSM」。
