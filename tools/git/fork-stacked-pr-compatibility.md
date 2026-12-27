---
title: 維護版 fork 疊多個 PR：mock 缺匯出、migration 撞號或同名表不同欄位、功能悄悄消失、只有自己的建置會壞
scope: tools/git
status: active
updated: 2026-12-28
tags: [fork, patch-queue, migration, schema, lockfile, mock, pull-request]
---

# 維護版 fork 疊多個 PR 才出現的問題

重建流程本身見 [長期維護 fork](long-lived-fork-patch-queue.md)。

- **「沒有衝突」不等於可以帶。** 每個 PR 都要讀最新 head 的審查意見。曾把一個能乾淨合併的 PR 列入，審查其實指出逾時會讓 symlink 逃出工作目錄。
- **單獨看都對的 PR，合起來測試失敗。** 常見原因：測試的 mock 少了別的 PR 新增的匯出（改成展開真實模組再覆寫）；某個 PR 改了預設值，另一個 PR 的 e2e 點擊變成反效果。把每個 PR 單獨放到上游主線再測，可分辨是誰的問題。

## 資料庫 migration

- **PR 被重寫後，表名相同但欄位不同。** `CREATE TABLE IF NOT EXISTS` 會直接略過，之後才壞掉。要寫轉換步驟，並用舊版 schema 加測一條升級路徑。
- 兩個 PR 占用同一個 schema 版本時，先看正式資料庫已到哪一版、實際建了什麼，再把衝突的步驟往後編號，且每一步都能重複執行。
- 回滾需要升級前的資料庫備份。

## 升級後某個按鈕消失，沒有錯誤

patch A 的紀錄寫「行為已併入 B」，同一輪又把 B 延後；畫面元件仍檢查 B 才會傳入的 prop。延後或移除 patch 前，搜尋清單裡有沒有「已併入它」的項目。發版後實際操作每個自訂功能。

## 維護版崩潰，上游同版卻沒有人回報

先比 lockfile：重建時一個以 `^` 宣告的間接依賴升了版。

1. 先跑 `git diff <上游 tag> <自己的 tag> -- <lockfile>`，再讀原始碼。
2. lockfile 衝突時以上游版本為底，只補自己 patch 需要的依賴，不要整份重新解析。
3. 說「上游也有這個問題」之前，實際跑上游的正式建置。
