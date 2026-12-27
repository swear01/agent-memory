---
title: Prism Launcher 更新 CurseForge 整合包後模組消失：從 log 與 CDN 補回
scope: tools/prismlauncher
tool: prismlauncher
status: active
created: 2026-09-17
updated: 2026-12-28
---

# Prism Launcher 更新 CurseForge 整合包後模組消失：從 log 與 CDN 補回

症狀（Windows 11、Prism 11.1.0，例：Vault Hunters Third Edition - Remastered）：執行 Update Pack 後，啟動時崩潰：

```text
ModLoadingException: Mod highlighter requires iceberg 1.0.30 or above
Currently, iceberg is not installed
```

`minecraft/mods` 從 160 個 jar 剩下 overrides 自帶的 3 個。重複更新不會補下載，因為啟動器只比對版本差分。原因：更新先移除舊模組再下載，途中跳過 blocked mods（作者禁止第三方下載）彈窗、逾時或中斷，就只剩 overrides。

修復前先備份整個實例目錄。

## 不重裝，直接補回模組

- `<instance-dir>/flame/manifest.json` 列出整合包宣告的全部 `projectID`/`fileID`，用來核對數量。
- `<appdata>/PrismLauncher/logs/PrismLauncher-1.log` 記有中斷那次每個模組的直連網址（部分是 `cdn.modrinth.com`）：

  ```text
  Will download "https://edge.forgecdn.net/files/<part1>/<part2>/<filename>" to ".../minecraft/mods/<filename>"
  ```

- CurseForge Edge CDN 規則：`fileID = part1 * 1000 + part2`（例：`files/4035/917/` 對應 `4035917`）。直接 HTTP GET，不需要 API Token。
- Blocked mods 由使用者手動下載，再移入 `minecraft/mods`。

## 找回按鍵與伺服器列表

刪掉的舊實例可能在該磁碟的 `$Recycle.Bin`（例如 `E:\$Recycle.Bin`），找含有 `options.txt`、`servers.dat` 的資料夾。小地圖路標在 `xaero/`，也要一起救。`javaw.exe` 完全退出後才能放回 `options.txt`，否則會被遊戲關閉時的寫回蓋掉。
