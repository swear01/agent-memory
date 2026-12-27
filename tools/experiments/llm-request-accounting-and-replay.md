---
title: 程式內呼叫 LLM 的實驗：請求次數、預算與重播怎麼算才對
scope: tools/experiments
status: active
updated: 2026-12-28
tags: [experiments, llm, replay, budget, retry, sse, telemetry]
---

## 一輪不等於一次請求

- 失敗的回合也要扣額度，否則服務故障時每一輪都會再呼叫一次。測試「連續六輪失敗，只允許四次請求」這類情況。
- 比較等預算的兩組時，關掉會額外花請求的自動修復，或兩邊都算進去。設定了 K 次抽樣，要確認第一輪也照做。
- 合併多份回答前，先對每份去重並限額。先合併再套用總上限，第一份就會把後面的擠掉。
- reasoning tokens 已包含在 completion tokens，不要重複加。

## HTTP 200 不等於拿到答案

傳輸狀態、SSE 的 `[DONE]`／EOF／錯誤、finish reason、內容的位元組與 hash、JSON 解析結果各自保存。沒有 finish reason 就不要說是 token 上限造成。空候選、空白、截斷、格式錯誤要分成不同類別。

## 換一個 HTTP client 就 403 或答案不同

用 Python 另寫的探針可能因 user agent 等差異被拒，送出的內容也和正式程式不同。比較 prompt 時重用正式的傳輸程式，或只加很薄的命令列入口。伺服器端固定 `response_format` 時，prompt 裡寫的格式仍受那份 schema 限制。

## 重播

- 快取鍵用整個請求 JSON 的位元組雜湊，包含模型、schema 與各選項。程式改了 prompt 的一個字，舊回應就對不上；重播歷史結果要用當時的 commit。
- 已停用的環境變數可能被默默忽略，實際走到別的模型。從送出的請求確認模型。
- 注入候選後，下一輪的請求自然會不同。第一輪通常還沒有歷史，拿它做「有無歷史」的對照看不出差別，先檢查原始請求真的有差異。
- 固定回應重播只證明「這個回答導致這個結果」。模型會不會再給同樣的回答，要另外抽樣。
