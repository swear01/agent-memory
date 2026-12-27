---
title: 兩個程序用 JSONL 檔傳訊息：回覆都在檔案裡卻逾時、主程式先結束、smoke 假通過
scope: tools/experiments
status: active
updated: 2026-12-28
tags: [jsonl, ipc, polling, cpp, python, race]
---

情境：C++ 主程式把 request append 到一個 JSONL 檔，Python 程序輪詢、呼叫 API，再把 K 筆回覆 append 到另一個檔。

## 大訊息整筆消失

讀取端報 `Expecting ',' delimiter: line 1 column <很大的數>`，事後看檔案卻是合法 JSON：`readline()` 讀到寫了一半的行，offset 仍往前推。行尾沒有 `\n` 時 offset 不動，下次重讀。

## 回覆都在檔案裡，等待端卻逾時

- 真正原因是手寫的 JSON 字串解析函式讀不了數字欄位 `"sample_id": 1`，每筆都變成預設的 0，去重後永遠湊不滿 K 筆。先前懷疑 API 慢、`tellg()` 在 EOF 回傳 -1 都不是主因（-1 仍不要存成 offset）。
- 等待迴圈記錄每筆解析出的 ID 和已收到的集合，逾時時一起印出。解析失敗不要默默填 0。用真實回覆檔當 parser 的測試資料。

## 其他會得到假結果的情況

- **主程式先結束**：request 在階段結束時才寫出，回覆要數秒，主程式常已離開。讓輔助程序事後清完佇列，只會讓回覆檔變齊，主程式仍沒讀到。寫出後同步等這一批（設上限）再繼續。
- **兩次執行互相污染**：固定的 `/tmp/<名稱>_req.jsonl` 會被上次沒停掉的程序繼續寫入。每次用 `mktemp -d` 建自己的目錄，只結束自己記下的 PID。
- **smoke 通過，其實什麼都沒跑**：主程式一啟動就 crash 時，「回覆數 = request 數 × K」仍成立。先要求 request 數大於 0。
