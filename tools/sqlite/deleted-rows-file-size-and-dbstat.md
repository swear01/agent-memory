---
title: "SQLite 整理、大量刪除與 dbstat 會卡住線上服務多久，以及大小估算變成 0"
scope: tools/sqlite
status: active
updated: 2026-12-31
tags: [sqlite, vacuum, incremental_vacuum, dbstat, fts]
---

# SQLite 整理、大量刪除與 dbstat 會卡住線上服務多久

- **一次性整理用原地 `VACUUM`，在服務啟動前跑**：離開 WAL、拿獨占鎖、再執行；被強制中斷時 SQLite 自己復原。要先空出約 2.2 倍的有效資料量，不夠就跳過。
- **`VACUUM INTO` 新檔再改名換上有風險**：另一個程序若已開著舊檔，會用同一個路徑讀到新檔的 journal 或 WAL，可能弄壞資料；Windows 還得先放鎖才能改名。只有確定沒有別的程序會開這個檔才用，空間只要 1.1 倍。
- **服務不能停時**，原地整理會一直擋住寫入，複製不會，但複製期間的新寫入不在新檔裡。
- **測速要先清快取，否則結論會相反。** 慢速雲端磁碟、2.7 GB、冷快取：原地 191 秒；複製 77 秒，加上 `quick_check` 和 fsync 又 286 秒。資料在快取裡時，複製加檢查反而快好幾倍。清掉單一檔案的快取：先 `os.fsync(fd)`，再 `os.posix_fadvise(fd, 0, 0, os.POSIX_FADV_DONTNEED)`。
- **單次查詢的列數也要用冷快取決定**：同時寫入的 session 在磁碟上交錯，一列可能就是一次磁碟讀取，`octet_length()` 也一樣。一次 2,000 列卡 2.2 秒，100 列約 0.15 秒，總時間差不多；有快取時兩者都在 11 ms 內，看不出問題。
- **長期做法：** `auto_vacuum=INCREMENTAL`（預設 0）加分批 `incremental_vacuum(500)`，每步中位數 18–53 ms。現有的庫要先設定，再跑一次完整 `VACUUM` 才會生效。`FULL` 每次刪除都搬頁面，寫入多時不划算。
- **分批回收後磁碟還是滿的**：長時間開著的讀取交易可能讓 WAL 無法截短。只限制每步耗時，仍可能一路寫到 `SQLITE_FULL`。每組限制搬移頁數（例如合計 500 頁），組末用零等待的 `PRAGMA wal_checkpoint(TRUNCATE)`，用完還原連線的 busy timeout。若回傳 busy，就先停；下次先重試 checkpoint，成功才繼續搬頁。即使中途出錯或剩餘空頁低於啟動門檻，也別漏掉已完成的部分。
- **驗證回收**：用另一條連線開讀取交易並實際查一次資料。確認首輪只搬一組、讀取交易未結束前再跑不會繼續搬。釋放讀取交易後，不新增刪除、不關主連線，再跑維護；比較主檔和 `-wal` 的合計大小，不能只看 freelist。
- 單執行緒服務一次刪 24 萬列卡住 16 秒，時間主要花在全文索引。刪除、統計、打包都要分小批。
- 8 GB 的庫用 `dbstat` 掃一次要 109 秒，不能放在即時頁面。需要大小就在寫入和刪除時累計。
- **`no such table: dbstat`**：Bun 1.3.14 的 macOS 版有、Linux 版沒有。準備估算的退路並標明是估計值。
- **估算結果是 0**：`LENGTH(a) + LENGTH(b)` 只要一欄是 NULL，整個式子就是 NULL。每欄都包 `COALESCE(LENGTH(x), 0)`。
