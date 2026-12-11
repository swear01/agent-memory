---
title: "Slay the Spire 2 模组排查：先看 godot.log 的 MissingMethodException"
scope: tools/games
status: active
updated: 2026-12-11
---

# Slay the Spire 2 模组排查：先看 godot.log 的 MissingMethodException

## Problem

macOS 上 StS2（Steam app 2868840）開局卡在 Neow 無法對話。原因是 Spirebird Stats（Workshop 3747979993，2026-06 後未更新）patch 了 `HoverTip.set_Id`，遊戲更新後該 setter 被移除；Neow 生成詛咒選項時讀 Cursed Pearl tooltip 觸發 patch，丟出 `System.MissingMethodException` 讓 `Neow.GenerateInitialOptions()` 失敗。

## Durable rule

- 卡關先 `grep -n "Exception" ~/Library/Application Support/SlayTheSpire2/logs/godot.log`；stack trace 裡的 patch 類別（例如 `CardStatsMod.Patch_*`）直接指出是哪個模組。舊 log 會輪替成 `godot<timestamp>.log`。
- 模組啟用狀態在 `~/Library/Application Support/SlayTheSpire2/steam/<steamid>/settings.save` 的 `mod_settings.mod_list`（`id`、`is_enabled`、`source`）；遊戲關閉時改、先備份。同一模組本地 `mods/` 與 Workshop 各一份時會有兩筆，遊戲只載一份。
- Workshop 模組位置：`~/Library/Application Support/Steam/steamapps/workshop/content/2868840/<id>/`；本地模組在 `SlayTheSpire2.app/Contents/MacOS/mods/`。
- 勝率／統計類替代：Spire Codex（Workshop 3747536911）較新且最多人用；未登入時 `upload=False`，附帶的 damage meter 預設開，會與其他傷害統計模組重疊，要在遊戲內 BaseLib 模組設定關。
- Workshop 訂閱數查詢用 Steam 公開 API `ISteamRemoteStorage/GetPublishedFileDetails/v1/`（POST `itemcount`、`publishedfileids[i]`），steamcommunity 網頁 WebFetch 容易 429。
- Steam 客戶端視窗無法用 computer-use 控制（helper process 無法授權）；訂閱／取消訂閱改用內建瀏覽器登入 steamcommunity.com 操作，`#SubscribeItemBtn` 有 `toggled` class 表示已訂閱。Steam 會自動下載或刪除檔案。

## Verification

2026-11-14：停用並取消訂閱 Spirebird 後，godot.log 顯示 Spire Codex v1.4.0 載入，使用者回報 Neow 恢復正常。

## 多人拿牌建議與安裝來源

需要多人手動選牌、畫面顯示模型機率時，先核對遊戲分支、作者發行包和實際載入的版本。遊戲的 `settings.save` 用 `steam_workshop` 標記工坊來源，用 `mods_directory` 標記裝在遊戲 `mods/` 的本機套件；同一個模組只啟用一份。

2026-12-11 在 Windows public-beta v0.115.0 確認：pqp 雖顯示初始化完成，`godot.log` 卻因 `EventSynchronizer.get_Events()` 缺失而列出 `Recommendations off`，連戰後選牌也關閉。排查時搜尋功能本身的狀態，並用適用角色的選牌局面測推理。多人選擇自行操作、偏好戰鬥外建議；若模組把戰鬥和獎勵選牌共用同一個高亮開關，可關高亮、從文字面板讀選牌機率。

《AI 決策學習》也有工坊項目。作者提醒工坊說明與實際下發版本可能有落差；當時用對應 beta 的 3.0.2 獨立包，核對 manifest、啟動日誌及 SpireNet v2.2 的選牌、地圖、商店測例。下次更新先重查工坊，若其版本和多人功能已對齊，可改用工坊管理更新。[工坊](https://steamcommunity.com/sharedfiles/filedetails/?id=3846750678) · [3.0.2 發行記錄](https://github.com/zyf072/Spire2_AIAdvisor/releases/tag/v3.0.2)

若同時有原版和模組進度，先查當次啟動日誌的 `UnifiedSavePath` 和實際寫入的槽位。啟用 Unified Save Path Forked 時，模組模式也會讀寫原版槽；直接修改舊的 `modded/profile1` 會改錯存檔。使用 Steam Cloud 時可比對目前槽位的本機內容與 Steam RemoteStorage 回讀值。[共用存檔模組說明](https://steamcommunity.com/sharedfiles/filedetails/?id=3762072145)
