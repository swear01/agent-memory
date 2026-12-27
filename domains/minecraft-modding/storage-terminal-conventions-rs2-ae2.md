---
title: "儲存模組終端機：RS2、AE2、EMI/JEI 的設定存放、流體操作與畫面細節"
scope: domains/minecraft-modding
status: active
updated: 2026-12-28
tags: [minecraft, refined-storage, applied-energistics, emi, jei, gui]
---

2026-07～08 讀 RS2、AE2 原始碼與實作所得，環境是 NeoForge 1.21.1。上游已用較新的 transfer API；1.21.1 仍是 `IFluidHandler`、`IEnergyStorage`，只能照搬行為。

## 終端機設定存在哪

- RS2：排序、顯示模式、資源類型寫進 client config，同一個遊戲實例的所有終端共用。AE2：存在每個實體終端的 NBT，多人共用；無線終端存在該物品上。
- 採 RS2 做法時，重開終端會先閃過預設值。在伺服器確認前，畫面先用磁碟上的偏好覆蓋顯示，不改 client menu。

## 非物品資源

- RS2 把物品、流體、化學品放在同一個 Grid，用資源類型篩選。手持滿容器右鍵是存入，手持空容器左鍵是取出；不把流體變成假物品放到游標上。
- RS2 的 Importer 預設全收，Exporter 必須指定 filter。
- 檢查「剛放下的預設方塊，玩家只用 GUI 能不能完成搬運」。程式直接設好 filter 的測試會漏掉「沒有畫面可以設」。

## 畫面細節

- 多種工作站的圖示輪播：EMI 和 JEI 都用真實時間每 1 秒換一個，不用遊戲 tick。
- 「自動對焦」和「與 EMI 同步」是兩個獨立設定。
- 捲軸：RS2 是 12×15 的滑塊，點擊與拖曳時滑塊中心跟著指標；可用原版的 enabled／disabled sprite。

數量卡在 64、封包截斷等顯示問題見 [GUI 與 Menu 同步](gui-and-menu-sync.md)；配方目錄留在 server，見 [server-owned catalog](../../tools/games/neoforge-server-owned-recipe-catalog.md)。
