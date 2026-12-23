---
title: "Slay the Spire 2 AI 選牌建議模組與存檔槽位的查核方法"
scope: tools/games
status: active
updated: 2026-12-24
---

# Slay the Spire 2 AI 選牌建議模組與存檔槽位的查核方法

## 多人拿牌建議與安裝來源

需要多人手動選牌、畫面顯示模型機率時，先核對遊戲分支、作者發行包和實際載入的版本。遊戲的 `settings.save` 用 `steam_workshop` 標記工坊來源，用 `mods_directory` 標記裝在遊戲 `mods/` 的本機套件；同一個模組只啟用一份。

在 Windows public-beta v0.115.0 確認：pqp 雖顯示初始化完成，`godot.log` 卻因 `EventSynchronizer.get_Events()` 缺失而列出 `Recommendations off`，連戰後選牌也關閉。排查時搜尋功能本身的狀態，並用適用角色的選牌局面測推理。多人選擇自行操作、偏好戰鬥外建議；若模組把戰鬥和獎勵選牌共用同一個高亮開關，可關高亮、從文字面板讀選牌機率。

《AI 決策學習》的工坊日誌與實際下發版號可能不同。查 Steam 當下提供給使用中分支的版本時，可透過 Steamworks 的 `ISteamUGC::DownloadItem` 暫存未訂閱的項目，用 `GetItemInstallInfo` 找到下載目錄，再讀 `AlphaDefectAdvisor.json` 的版本、最低遊戲版本和多人支援說明。核對前後訂閱清單與正式安裝來源，避免為了查版本啟用第二份模組。工坊版與 GitHub 版會先後更新（3.0.2 先上 GitHub，工坊其後才跟上），所以每次重新核對下載檔。兩邊版號相同後，再改用訂閱版。[工坊日誌](https://steamcommunity.com/sharedfiles/filedetails/changelog/3846750678) · [作者發布說明](https://github.com/zyf072/Spire2_AIAdvisor/blob/v3.0.2/docs/3.0.2/README.md)

查 AI 選牌百分比時，先辨認畫面欄位。面板的推薦機率由當局狀態和模型權重即時計算；卡牌下方的「本幕抓取率」來自獨立的歷史統計檔 `cardstats/card-picks-v1.json.gz`，分子是拿取次數，分母是該牌出現次數。核對樣本的遊戲版本、角色、模式與人數。3.0.2 適配 v0.115.0，但這份表仍採 v0.114.0 標準單人 A10 樣本。恐懼專用權重與千場分幕抓牌表只涵蓋故障機器人；只有分幕彙總的資料不能還原逐層抓取率。多人、當前版本的數據改由獨立補丁提供，做法見 [sts2-companion-patch-and-mod-settings](sts2-companion-patch-and-mod-settings.md)。[採樣方法](https://github.com/zyf072/Spire2_AIAdvisor/blob/v3.0.2/distribution/sampling/README.md) · [戰報版本目錄](https://spirenet.dev/data/data/versions.json)

若同時有原版和模組進度，先查當次啟動日誌的 `UnifiedSavePath` 和實際寫入的槽位。啟用 Unified Save Path Forked 時，模組模式也會讀寫原版槽；直接修改舊的 `modded/profile1` 會改錯存檔。使用 Steam Cloud 時可比對目前槽位的本機內容與 Steam RemoteStorage 回讀值。[共用存檔模組說明](https://steamcommunity.com/sharedfiles/filedetails/?id=3762072145)
