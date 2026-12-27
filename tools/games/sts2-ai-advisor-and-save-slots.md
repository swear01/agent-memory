---
title: Slay the Spire 2 AI 選牌建議：推薦沒出現、百分比是什麼、工坊實際版本、改錯存檔槽
scope: tools/games
status: active
updated: 2026-12-28
tags: [sts2, mod, ai-advisor, steamworks, save-slot]
---

## 推薦沒出現

先核對遊戲分支、發行包和實際載入的版本，再搜尋 log 裡功能本身的狀態，並用適用角色的選牌局面測推理。實例：v0.115.0 上 pqp 顯示初始化完成，`godot.log` 卻因缺 `EventSynchronizer.get_Events()` 列出 `Recommendations off`，連戰後選牌也關閉。

模組把戰鬥和獎勵選牌共用一個高亮開關時，可關高亮、從文字面板讀機率。

## 畫面上的百分比

《AI 決策學習》有兩種數字：

- 面板的推薦機率由當局狀態和模型權重即時計算。
- 卡牌下方的「本幕抓取率」來自歷史統計檔 `cardstats/card-picks-v1.json.gz`，是拿取次數除以出現次數。核對樣本的遊戲版本、角色、模式與人數：3.0.2 適配 v0.115.0，這份表仍是 v0.114.0 標準單人 A10。恐懼專用權重與千場分幕抓牌表只涵蓋故障機器人；分幕彙總還原不了逐層抓取率。

多人、當前版本的數據由獨立補丁提供，見 [自製補丁](sts2-companion-patch-and-mod-settings.md)。[採樣方法](https://github.com/zyf072/Spire2_AIAdvisor/blob/v3.0.2/distribution/sampling/README.md) · [戰報版本目錄](https://spirenet.dev/data/data/versions.json)

## 工坊實際下發的版本

工坊日誌與實際下發的版號可能不同，工坊和 GitHub 也會先後更新。用 Steamworks 的 `ISteamUGC::DownloadItem` 暫存未訂閱的項目，以 `GetItemInstallInfo` 找到目錄，讀 `AlphaDefectAdvisor.json` 的版本、最低遊戲版本和多人支援。前後核對訂閱清單，避免為了查版本啟用第二份模組。兩邊版號相同後再改用訂閱版。[工坊日誌](https://steamcommunity.com/sharedfiles/filedetails/changelog/3846750678) · [作者發布說明](https://github.com/zyf072/Spire2_AIAdvisor/blob/v3.0.2/docs/3.0.2/README.md)

## 原版和模組兩套進度

先查當次啟動日誌的 `UnifiedSavePath` 和實際寫入的槽位。啟用 Unified Save Path Forked 時，模組模式也會讀寫原版槽；直接改舊的 `modded/profile1` 會改錯存檔。有 Steam Cloud 時，比對本機內容與 RemoteStorage 回讀值。[共用存檔模組說明](https://steamcommunity.com/sharedfiles/filedetails/?id=3762072145)

私人細節：用 `qmd.sh --private` 搜尋「STS2 模組 偏好」
