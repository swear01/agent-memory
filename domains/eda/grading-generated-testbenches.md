---
title: 用正確 RTL 評分 AI 寫的 testbench 或 RTL：假 0 分、模擬逾時誤判與規格漏洞
scope: domains/eda
status: active
updated: 2026-12-29
tags: [vcs, uvm, testbench, golden-rtl, assertion, simulation, timeout, benchmark]
---

比較方法（通過率不能排名、mutation 怎麼算）見 [結果判讀](../../global/workflows/long-run-result-reading.md)。

## 每個測試點都失敗，分數是 0/N

- 評分器若看到 `Error:` 就判失敗，正確 RTL 自己跳的 assertion 會讓每點都掛。先分開看 testbench 的錯誤和 RTL 內部 assertion。
- 例：OpenTitan 的 `AssertConnected_A` 需要 RTL 用到特定 macro 才會通過；benchmark 的 RTL 沒用（或註解掉）該 macro 時，模擬一開始就報錯，testbench 怎麼寫都是 0 分。
- 做法：RTL assertion 另外列出，不算 testbench 失敗。用原本的 log 重算即可，不必重跑模型。

## 正確的設計被判超時：改用 cycle 判定後的細節（VCS 上驗證過）

- 實際時間混了主機負載，同機跑其他模擬時連參考設計都會 TIMEOUT。改由 testbench 在超過 cycle 上限時判 FAIL，上限取參考設計最慢 seed 的倍數（例如 10 倍，並設最小值）。
- seed 會隨機化 clock 時，上限用 cycle，不用模擬時間。
- 外層腳本看模擬時間有沒有前進，不限總時間：10 分鐘沒前進就重跑一次，再卡住記 INCONCLUSIVE（不算過也不算設計錯，離開碼要和成功不同）。
- zero-delay 無窮迴圈由模擬器直接停掉，判 FAIL；RTL 裡沒有 delay 的 `while(1)` 仍會落在 INCONCLUSIVE。
- 計算模擬時間的變數要夠寬：曾有舊程式在模擬時間超過約 2.1 秒後變成負數。

## 找失敗原因

- 不同次、不同模型錯在同一處，先懷疑規格或問答漏寫（例如沒寫回應後資料要維持多久）。
- 一個規格漏洞可能讓十幾個測試點一起失敗。數有幾種不同的原因，不要數失敗點數。
- 在副本只改一處再重跑，才能確認原因；看哪些失敗點轉為通過，並確認原本通過的沒有壞掉。只讀 log 和 RTL 推出的解釋可能聽起來合理卻是錯的。看過正確 RTL 才改的分數只算診斷，不當成績，也不回頭補進正式規格。
- **回答問題的 agent 只讀 RTL、不跑模擬，會漏掉時脈行為。** 例：grant 早到時模組提早回 idle、時脈被關，pulse 因此卡在 1；它卻答「照常出現」。
- agent 只拿空殼 DUT 試跑就交件時，時序算錯不會被發現。看它有沒有先照規格寫一個行為模型來測；但模型出自同一個誤解時也測不出來。
