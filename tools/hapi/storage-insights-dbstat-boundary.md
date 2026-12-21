---
title: HAPI storageInsights 的 dbstat 可用性與估算邊界
scope: tools/hapi
status: active
updated: 2026-12-22
---

# HAPI storageInsights 的 dbstat 可用性與估算邊界

症狀：storage insights 在 Linux CI 回傳 GET 500。原因是當時 Linux Bun 1.3.14 build 缺少 `ENABLE_DBSTAT_VTAB`，而開發用 macOS build 有此功能。production hub 也是 Linux，因此有部署風險；正式環境是否故障未經證實。

原修法：dbstat 缺失時，`storageInsights()` 以欄位內容長度估算每表 bytes，另保留精確行數，並以 `breakdownApproximate` 讓 API／UI 明示估算。測試需包含 fallback 路徑與 nullable 欄位加總。

可重用的檢查方式：對依賴 SQLite build 選項的功能，確認目標 runtime 實際支援情況，並測試缺少功能的路徑。內容長度估算不能冒充 dbstat 的頁面配置／實體磁碟用量；正式環境驗證與 Linux CI 結果分開記錄。未來 Bun build 是否仍缺 dbstat，須重新檢查。

查 HAPI DB 前先確認 owner。Hub 維運其設定的 `hapi.db` 和 WAL／SHM；Runner 的 state／logs 與 agent 自己的 DB 是不同來源。不要假設每個 Runner 各有一份 DB，也不需為不存在的資源新增 RPC。儲存頁的正式部署未經證實。
