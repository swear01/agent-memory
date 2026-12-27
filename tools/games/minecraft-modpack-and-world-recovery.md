---
title: "Minecraft 整合包重建：判斷版本、替換 JAR 與封裝"
scope: tools/games
status: active
updated: 2026-12-28
tags: [minecraft, modpack, mrpack, curseforge, cursemaven, vault-hunters]
---

世界的裁剪與復原查核見 [世界裁剪](minecraft-world-trimming.md)。

## 只有備份時，判斷正確的版本

- 看兩種證據：世界存檔最後載入的模組 ID／版本，以及 `mods/` 的 JAR 雜湊對官方歷史包。兩者可能不同，分開記錄。manifest、選單或 `config/bcc-common.toml` 的版本字串常過期，不要用最新版代替。
- **官方 Server Pack 的 `manifest.json` 可能落後於它的 `mods/`**，不要直接拿來做客戶端包，逐檔以 sha1 比對。CurseForge 清單也可能不完整：GTNH 只列 22 個模組，另有 215 個由作者的下載站提供。
- 比對時的假差異：把 Forge 的 `libraries/` 或 `.fabric` 快取當成模組；讀了 JAR 描述檔的過時版本；描述檔有非 UTF-8 字元而漏讀；算進 JAR 內多餘的 class 副本；核心容器內的子模組被報成「缺件」。

## 用下載取代 JAR

- 完整成品的 SHA256／SHA512 相同才替換；檔名和版本相同仍可能有 class 不同。403／404 不等於自訂模組，保留 JAR。
- `https://www.cursemaven.com/curse/maven/x-<project>/<file>/x-<project>-<file>.jar` 只需編號即可下載。**手動下載全部 404、Gradle 卻正常** 是路徑錯：`/maven/curse/maven/...` 已失效（約 2026-07 起）。
- forgecdn 網址檔名要完全正確且分大小寫，否則 403／404。

## 封裝與匯入

- **主選單出現「Please Change Me」預設背景。** 封裝規則濾掉了官方資源目錄（`packmenu`、Patchouli 書籍、建築結構）。以官方包的完整檔案清單核對。
- 世界資料夾裡可能混入伺服器 JAR、模組與設定。Prism 不會載入放在存檔裡的模組，要移回實例的正確位置。
- 伺服器包改客戶端包時，要補上缺少的客戶端模組。側別看 JAR 內的宣告，不看檔名；官方客戶端清單也會引用資源包，不要當成缺少的模組。
- 套件名稱含 Server 不代表要跑伺服器。客戶端 MRPACK 用 Prism「新增實例 → 匯入」；普通地圖選對遊戲版本後解壓到 `saves`。匯入會重設遊玩時間，要保留就另查原實例的 cfg。

## Vault Hunters 伺服器

- **調整寶箱掉落量。** 內建 `vaultLoot` 沒有 1.25 倍這種細項。改 `config/the_vault/gen/1.0/loot_tables/` 的 uniform roll，先保留原檔；升級可能覆蓋，不要重複乘。`the_vault reloadcfg gen` 可載入，主執行緒停頓約 11 秒，無人在線時做。
- FIFO 控制台是單向寫入，結果看 `journalctl` 或 `logs/latest.log`。只要在線名單時用 server-list ping 的 sample，不必開 RCON。

私人細節：用 `qmd.sh --private` 搜尋「Minecraft 伺服器」；世界修復的交付紀錄在私人庫 `projects/minecraft-prism-recovery/final-delivery.md`
