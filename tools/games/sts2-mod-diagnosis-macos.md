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

《AI 決策學習》的工坊日誌與實際下發版號可能不同。查 Steam 當下提供給使用中分支的版本時，可透過 Steamworks 的 `ISteamUGC::DownloadItem` 暫存未訂閱的項目，用 `GetItemInstallInfo` 找到下載目錄，再讀 `AlphaDefectAdvisor.json` 的版本、最低遊戲版本和多人支援說明。核對前後訂閱清單與正式安裝來源，避免為了查版本啟用第二份模組。2026-12-11 在 public-beta v0.115.0 實測，工坊日誌列 3.0.1，下載檔是單人版 2.1.1，支援多人建議的 3.0.2 當次只從 GitHub 發布。後續更新時重新取樣。[工坊日誌](https://steamcommunity.com/sharedfiles/filedetails/changelog/3846750678) · [作者發布說明](https://github.com/zyf072/Spire2_AIAdvisor/blob/v3.0.2/docs/3.0.2/README.md)

查 AI 選牌百分比時，先辨認畫面欄位。面板的推薦機率由當局狀態和模型權重即時計算；卡牌下方的「本幕抓取率」來自獨立的歷史統計檔 `cardstats/card-picks-v1.json.gz`，分子是拿取次數，分母是該牌出現次數。核對樣本的遊戲版本、角色、模式與人數。3.0.2 適配 v0.115.0，但這份表仍採 v0.114.0 標準單人 A10 樣本。當時可核實的恐懼專用權重與千場分幕抓牌表只涵蓋故障機器人，使用者因此選擇維持官方安裝。重新評估時先查戰報版本目錄；只有分幕彙總的資料不能還原逐層抓取率。[採樣方法](https://github.com/zyf072/Spire2_AIAdvisor/blob/v3.0.2/distribution/sampling/README.md) · [戰報版本目錄](https://spirenet.dev/data/data/versions.json)

若同時有原版和模組進度，先查當次啟動日誌的 `UnifiedSavePath` 和實際寫入的槽位。啟用 Unified Save Path Forked 時，模組模式也會讀寫原版槽；直接修改舊的 `modded/profile1` 會改錯存檔。使用 Steam Cloud 時可比對目前槽位的本機內容與 Steam RemoteStorage 回讀值。[共用存檔模組說明](https://steamcommunity.com/sharedfiles/filedetails/?id=3762072145)
