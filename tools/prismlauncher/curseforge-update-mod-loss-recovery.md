---
title: Prism Launcher 更新 CurseForge 整合包丟失模組的成因、復原與按鍵設定保留
scope: tools/prismlauncher
tool: prismlauncher
machine: swop
status: verified
created: 2026-09-17
updated: 2026-12-22
---

# Prism Launcher 更新 CurseForge 整合包丟失模組的成因、復原與按鍵設定保留

## 症狀

在 Windows 11 的 Prism Launcher (11.1.0) 對 CurseForge 整合包執行「更新整合包 (Update Pack)」（例：Vault Hunters Third Edition - Remastered）後，啟動遊戲會在 pre-loading 階段崩潰：

```text
ModLoadingException: Mod highlighter requires iceberg 1.0.30 or above
Currently, iceberg is not installed
Caused by: java.lang.NoClassDefFoundError: top/theillusivec4/curios/api/type/capability/ICurioItem
```

`minecraft/mods` 原本的 160 個模組全被清空，只剩整合包 overrides 自帶的 3 個 jar（`buildscape`、`the_vault`、`Highlighter`）。重複點擊更新不會補下載消失的 157 個相依模組，因為啟動器只比對版本差分。更新或重建後，玩家的自訂按鍵與伺服器列表也會消失。

## 根因

- CurseForge 部分模組作者關閉了第三方啟動器的自動下載授權（Blocked Mods），需要手動下載。
- Prism 更新流程先排程把舊模組移到刪除清單，接著連網抓新模組。若這一階段遇到 blocked mods 彈窗被跳過、網路逾時或中斷，啟動器只會解壓新版 zip 內的 `overrides` 目錄。結果是舊模組全被抹除，新模組也沒有下載到位。
- 模組參數存在 `config/`。玩家的自訂按鍵綁定、GUI 縮放、視野 (FOV) 與音量存在根目錄的 `options.txt`；伺服器列表在 `servers.dat`；小地圖路標在 `xaero/`。更新或刪除實例時若沒有備份這些根目錄檔案，會一併消失。
- 遊戲關閉時會寫回 `options.txt`（write-back race）：Minecraft 啟動時把它讀入記憶體，關閉進程的瞬間再把記憶體中的當前值寫回。若遊戲執行中放回舊的 `options.txt`，關閉時會被記憶體中的值覆蓋，還原失效。

## 復原 SOP

1. **先完整備份實例目錄**：修復前複製整套 `<instance-dir>`（例如 `<instance-dir>_backup_settings`），保留 `instance.cfg`、`config/`、`vault-settings/`、`defaultconfigs/` 與 `fancymenu_data/`。
2. **從回收筒救回舊的設定**：若 `options.txt`、`servers.dat` 或 `xaero/` 遺失，檢查對應磁碟的 `$Recycle.Bin`（例如 `E:\$Recycle.Bin`），找含有 `options.txt`、`servers.dat` 與 `vault_soundOptions.txt` 的回收資料夾。先把整個舊實例暫存到獨立目錄（如 `<instance-dir>_original_recovered`）備用。
3. **取得官方模組清單與下載來源**：
   - `<instance-dir>/flame/manifest.json` 列出整合包宣告的完整檔案數（如 160 個 `projectID`/`fileID`）。
   - 先前中斷的抓取記錄在 `<appdata>/PrismLauncher/logs/PrismLauncher-1.log`，裡面記有每個模組的直連 CDN 網址：

   ```text
   Will download "https://edge.forgecdn.net/files/<part1>/<part2>/<filename>" to ".../minecraft/mods/<filename>"
   ```

   - CurseForge Edge CDN 規則：`fileID = part1 * 1000 + part2`（例：`files/4035/917/` 對應 fileID `4035917`）。直接用 HTTP GET 下載，不需要 API Token，也沒有頻寬限制。
   - 若模組已轉到 Modrinth（例如 `BuildersDelight`），可直接取用日誌中的 `cdn.modrinth.com` 網址。
   - Blocked mods：使用者手動下載到 `<downloads>` 的檔案（如 `neoncraft2-2.2.jar`），直接移入 `minecraft/mods`。
4. **並行補下載其餘模組**：用 Python `ThreadPoolExecutor` 批次下載缺少的 150+ 個 `.jar` 到 `minecraft/mods`，並確認檔案大小大於 0。
5. **確認 Minecraft 已退出後才還原 config 與 options.txt**：
   - 必須確認 Minecraft (`javaw.exe`) 完全關閉才進行覆蓋；或啟動背景守護行程，等它退出後再覆蓋。
   - 進程退出後再覆蓋，就能避開關閉時寫回預設值的問題。

   ```powershell
   $proc = Get-Process -Name javaw -ErrorAction SilentlyContinue
   if ($proc) { $proc.WaitForExit() }
   Start-Sleep -Seconds 1
   Copy-Item "<recovered>/options.txt" "<instance>/minecraft/options.txt" -Force
   Copy-Item "<recovered>/servers.dat" "<instance>/minecraft/servers.dat" -Force
   Copy-Item "<recovered>/config/*" "<instance>/minecraft/config" -Recurse -Force
   Copy-Item "<recovered>/xaero/*" "<instance>/minecraft/xaero" -Recurse -Force
   ```

6. **驗證**：比對 `minecraft/mods` 的 `.jar` 數量與 `manifest.json` 是否 1:1；啟動遊戲，確認自訂按鍵與伺服器列表完整保留。
