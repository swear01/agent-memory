---
title: 長時間資料生成：逐筆通過 99.5%，正式入庫只有 64%
scope: global/workflows
status: active
updated: 2026-12-28
tags: [dataset, batch, resume, provenance, metadata, promotion, pilot]
---

# 逐筆通過 99.5%，正式入庫只有 64%

「逐筆生成 → 整組驗證 → 原子入庫」的批次在重構路徑後 resume，跑了 13 小時才發現。資料大多是好的，擋住的是整組的來源紀錄檢查。

**原因：**

1. 重構搬了檔案路徑，入庫程式把新的 dependency hash「合併」進舊 metadata，新舊路徑並存，實際檔案數對不上。更新 dependency 清單時要整份取代。
2. 預設值掩蓋了缺欄位：有的組沒寫明 runner，重播時套用舊預設路徑，import 失敗。必要欄位缺漏就失敗，不要套預設值。
3. 執行程式的內容真的變了，續跑時 fingerprint 不符。
4. 「已接受」和「已入庫」混在一起計數，達標的其實是前者。完成與否只看已入庫的數量。

resume 前，每一種 backend／runner 各挑一組，從生成一路走到正式入庫。

**能不能只重算 hash：**

- 只是搬路徑、內容相同：可以。保存新位置的檔案後重算，再跑完整驗證。
- 執行程式的內容變了：不行，改 hash 等於宣稱舊資料是新程式產生的。用原版程式繼續，或用新版全部重做。
- 同一組混有不同版本的驗證紀錄時，逐筆按自己的版本驗證，不要只改版本號。

私人細節：用 `qmd.sh --private` 搜尋「dataset 入庫 決定」。
