---
title: "macOS 用 autofs 掛整個 NFS 家目錄；macOS 26 沒有可用的 NIS"
scope: tools/macos
status: active
updated: 2026-12-28
---

# macOS 用 autofs 掛整個 NFS 家目錄；macOS 26 沒有可用的 NIS

目標：把整個 `<nas>:<export>` 掛到 `<remote-home>`，而不是用 `auto_home` wildcard 逐人掛載。

## 設定

- `/etc/auto_master` 保留預設的 `/- -static`，停用原本的 `<remote-home> auto_home` 項目。`/etc/fstab` 加入：

  ```fstab
  <nas>:<export> <remote-home> nfs rw,hard,intr,resvport,vers=4 0 0
  ```

- 先正常卸載 `/System/Volumes/Data/<remote-home>` 底下的子掛載與舊的 `auto_home` 掛載，再執行 `sudo automount -vc`。Finder 開著該資料夾時會一直忙碌，要先關閉或重新啟動 Finder。
- 解析 `mount` 輸出時，來源可能含空格（`map auto_home on ...`），應找 `on` 後面的欄位，不能數固定欄位。

## 確認

```text
map -static on /System/Volumes/Data/<remote-home> (autofs, automounted, nobrowse)
<nas>:<export> on /System/Volumes/Data/<remote-home> (nfs, nodev, nosuid, automounted, nobrowse)
```

## macOS 26.6.2 的 NIS

- Directory Utility 的「服務」只列出 Active Directory 與 LDAPv3，Apple 文件也只說明這兩種。
- 系統仍帶有 `NIS.daplug` 與 `BSD.daplug`，但沒有 `ypbind`、`ypwhich`、`ypcat` 等命令，`odutil show nodenames` 沒有 `/NIS`，`/System/Library/OpenDirectory/Modules` 也沒有 NIS module。看到 `.daplug` 不代表能登入。
- 可行做法：本機帳號（UID 要與 NFS 上的相符）搭配 NFS；需要集中驗證時改評估 LDAP。

私人細節：用 `qmd.sh --private` 搜尋「autofs」。
