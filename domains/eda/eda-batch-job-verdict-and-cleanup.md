---
title: "EDA batch job：授權中斷像大批失敗、`$fsdbDumpfile` 未定義、檢查腳本漏抓 VIOLATED"
scope: domains/eda
status: verified
updated: 2026-12-28
---

# EDA batch job：授權中斷與檢查腳本漏抓

工具中途死掉、殘留行程、磁碟與 checkpoint 清理見 [eda batch job verdict and cleanup dead jobs](eda-batch-job-verdict-and-cleanup-dead-jobs.md)；簽核腳本的假通過見 [signoff script false pass](signoff-script-false-pass.md)。

## 大批失敗與啟動錯誤

- 大批案例突然失敗，先看 log 是不是授權中斷。VCS 用 `-licwait`／`+vcs+lic+wait`，Innovus 用 `innovus -wait <分鐘>` 排隊，和設計失敗分開記。
- VCS 的 `$fatal` 可能仍 exit 0。要有 PASS marker 且沒有錯誤訊息才算通過。
- `$fsdbDumpfile` 未定義：該主機沒有 Verdi PLI。在本機副本拿掉 `+define+FSDB` 與 `+fsdbon`。
- 工具 launcher 出現 `_Py_LegacyLocaleDetected` 代表選到不相容的 Python。

## 檢查腳本漏抓或誤報

- **DC 極小的違例寫成 `0.0000 (VIOLATED: increase significant digits)`。** 只抓 `(VIOLATED)` 會漏。比對 `VIOLATED` 開頭，要求每個 path group 都有判定，再和 QoR 的 path 數對帳。
- 剛好在門檻上的值會被浮點誤差判 FAIL。用十進位解析後換成整數（例如 fs）再比，測門檻下一格、剛好、上一格。
- 「沒有用到被禁的 cell」會放過同樣慢的替代品。改成確認目標暫存器全部屬於允許的類型。
- 修改分批進行後舊檢查誤報 FAIL 時，不要放寬檢查或手改結果；另寫一份認得所有批次的檢查，兩份並存。

私人細節：用 qmd.sh --private 搜尋「暫存目錄 launcher」
