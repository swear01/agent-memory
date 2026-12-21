---
title: Inari Gaia NFS 整體 `<remote-home>` 掛載與 macOS 26 NIS 限制
scope: machines/inari
machine: inari
status: active
created: 2026-08-23
updated: 2026-12-22
tags:
  - macos
  - nfs
  - autofs
  - nis
  - opendirectory
---

# Inari Gaia NFS 整體 `<remote-home>` 掛載

Inari 使用 macOS 內建 autofs 的 `-static` map，把整個 `192.168.1.200:/volume1/nfs-home` 掛到 `<remote-home>`。不要使用 `auto_home` wildcard 只掛 `<home>`。

## 設定

- `/etc/auto_master` 保留預設的 `/- -static`，停用原本的 `<remote-home> auto_home` 項目。`/etc/fstab` 使用：

  ```fstab
  192.168.1.200:/volume1/nfs-home <remote-home> nfs rw,hard,intr,resvport,vers=4 0 0
  ```

- 套用前必須先正常卸載 `/System/Volumes/Data/<remote-home>/<entry>` 的子 NFS 掛載與 `/System/Volumes/Data/<remote-home>` 的舊 `auto_home` autofs 掛載，再執行 `sudo automount -vc`。Finder 若正開著 `<remote-home>`，要先關閉或重新啟動 Finder，否則子掛載會保持忙碌。
- `mount` 輸出的來源可能含空格，例如 `map auto_home on ...`，不可假設掛載點永遠是固定欄位。應找出文字 `on` 後面的欄位。

## 確認掛載

- 掛載後 `mount` 應顯示類似：

  ```text
  map -static on /System/Volumes/Data/<remote-home> (autofs, automounted, nobrowse)
  192.168.1.200:/volume1/nfs-home on /System/Volumes/Data/<remote-home> (nfs, nodev, nosuid, automounted, nobrowse)
  ```

- 本機帳號 `inari` 可在 Finder 以 `Command-Shift-G` 開啟 `<remote-home>`，列出 Gaia NFS 根目錄並讀取 `<home>`。寫入權限仍由 NFS 上的 UID/GID 與 mode 決定。

## macOS 26.6.2 的 NIS 限制

- Inari 的 Directory Utility「服務」頁面實際只列出 `Active Directory` 與 `LDAPv3`。Apple 現行 macOS 26 Directory Utility 文件也只說明這兩種連線。
- 系統映像仍帶有已簽署的 `NIS.daplug` 與 `BSD.daplug`，而且 bundle metadata 是用 macOS 26.6.1 SDK 建置。這只能證明舊的設定 UI bundle 仍被打包，不能證明 NIS identity/authentication runtime 可用。
- 實機沒有 `ypbind`、`ypwhich`、`ypcat`、`ypmatch`、`yppasswd` 等客戶端命令。`odutil show nodenames` 也沒有 `/NIS`，`/System/Library/OpenDirectory/Modules` 沒有 NIS module。
- Apple 已把舊 DirectoryService plug-in 架構標示為 deprecated／retired。基於現行公開介面與實機元件，macOS 26.6.2 沒有可安全採用的受支援 NIS 登入設定路徑。不要因為看到 `.daplug` 就嘗試呼叫私有 custom call。
- Inari 目前採本機帳號搭配完整 `<remote-home>` NFS。若日後必須集中驗證，再另外評估 LDAP 或建立 UID/GID 相符的本機帳號。不把未驗證的隱藏 NIS 路徑當正式方案。
