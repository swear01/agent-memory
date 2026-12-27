---
title: "批次跑 EDA：斷線中斷、誤判 license 不足、log 塞滿磁碟、SDF 模擬並行太多反而慢、合併 patch 後少功能"
scope: domains/eda
status: active
updated: 2026-12-28
tags: [dc_shell, simv, batch, ssh, nfs, license, nice, merge]
---

## nohup 了，終端斷線後 dc_shell 或 simv 仍中斷

log 結尾是 `Received Signal 1`／`Process terminated by hangup`：EDA 工具自己處理 SIGHUP，`nohup` 擋不住。用 `setsid nohup bash <script> > /dev/null 2>&1 < /dev/null &`。

## 多個工作同時拿不到 license

先測 license server 的 port（`nc -vz <host> <port>`），再判斷是不是席位用完。曾把 `No route to host` 的斷線當成席位不足，停掉三個正在跑的工作，沒有任何幫助。

## Gate sim 的 log 塞滿磁碟

timing violation 大量出現時每一筆都寫進 log，單一檔案可到 11–75 GB。啟動時就限制 log 大小，或違規數達上限就結束模擬；這種 run 的結論在前幾筆就決定了。清理時保留頭尾各 20 KB。

## SSH 認證後卡住

連得上、但 SSH 認證後卡住，而且共用 home 的主機一起發生：多半是共用 home 掛住（推測）。降低重試頻率，每分鐘對多台重試曾疑似讓來源 IP 被擋。

## 平行跑 SDF gate sim：同時開太多反而更慢

- 帶 SDF 的 gate sim 受記憶體頻寬限制，不是核心數。同一個 pattern，同時跑 6 個時 67 秒，在 32 執行緒的機器上同時跑 40 個要 309 秒，總產出只多約四成，單一模擬卻慢 4.6 倍。先量兩三種並行數，再決定上限，並分到多台機器。
- 背景工作都設 nice 19 時，會和別人的 nice 19 平分 CPU。有期限的正式模擬用中等 nice（例如 5），既會排在背景工作前面，也不擠一般優先權的人。

## 週期寫在兩個地方

**週期不要只由外層 wrapper 改寫。** SDC 檔內留著舊週期時，直接執行 `dc_shell -f syn.tcl` 會用錯的週期合成。交付的 SDC、testbench、README 要是同一個數字；由 toggle rate 換算每週期翻轉次數時也用實際週期。

## 自動合併多人的 RTL patch

- **合併沒有衝突，卻少了一個功能。** 某個訊號的宣告不見後，Verilog 把它當成隱含的 1-bit net，照樣能編譯。合併後固定跑兩道檢查：`` `default_nettype none `` 讓未宣告的 net 變成錯誤，以及逐項確認每個功能的特徵行還在。
- **假衝突：** 基準檔是唯讀時，`cp` 覆寫失敗但腳本繼續跑，三方合併用到錯的 ancestor。用 `cp -f … || exit 1`，並在重建前清掉舊輸出。

## 清理與歸檔

- 保留重跑必需的 source、bench、filelist、reference。製程 library 只留引用；FSDB/VCD、工具 binary 與 cache 不存。
- 用檔頭 regex 判斷「工具產生的檔」曾把手寫 RTL 也算進去；和 git 比對內容雜湊，比不到的手寫檔留下。

相關：[detached remote job launch](../../tools/ssh/detached-remote-job-launch.md)、[eda batch job verdict and cleanup](eda-batch-job-verdict-and-cleanup.md)、[signoff script false pass](signoff-script-false-pass.md)

私人細節：用 `qmd.sh --private` 搜尋「remote eda job and signoff checks」。
