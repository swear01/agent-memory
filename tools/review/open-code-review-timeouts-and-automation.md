---
title: "Open Code Review：逾時、partial（context compression）、結束碼、升級與包成服務"
scope: tools/review
status: active
updated: 2026-12-28
---

以 OCR 1.13.5–1.14.11 觀察；升級後先重驗。

## 小 diff 也報 `file review exhausted its task deadline (--timeout)`

- 每個 group 的期限是 `--timeout × 輪數`。`--effort` low／medium／high 對應 1／2／3 輪，預設 medium，所以 `--timeout 15` 實際是 30 分鐘。改成 `low` 會把期限一併砍半，要同時調高 `--timeout`。
- 時間主要花在模型思考，不是檔案大小：曾有 400–500 行的檔案逾時，1,719 行的卻完成。單一檔案內部是串行往返，加大 `--concurrency` 縮不短最慢的那個。
- 外層的硬性期限要大於 `--timeout × 輪數`。

## 結果是 `partial`：`stopped because context compression exceeded its threshold`

- coverage failures 列出的可能是很小的單行生成 JSON（曾見 590 B）。問題不在該檔大小，而是 1.13.13 的 `code_search` 最多回 100 個 match 卻不截斷每行，搜尋字落在單行生成檔時可回傳 1.6 MB，超過 `MAX_TOKENS 200000 × 0.8`，壓縮也降不下來。`file_read` 有上限，不是原因。
- 升級到 v1.14.11 以上：只回傳命中點前後最多 512 B。
- 暫時緩解：在 `.opencodereview/rule.json` 排除生成檔。它只影響選檔，`code_search` 仍會搜尋整個 repo。
- 估計回傳大小：`git grep -n --max-count 101 -F <key> <sha> | head -100 | wc -c`。workspace 若用完就刪，coverage failures 要先寫進服務 log。

## 結束碼與輸出

- 1.13.12 起，complete、skipped、只因 budget 而 partial 的結束碼為 0；failed、quota、cancelled 為 1。先解析 stdout 的 JSON，不能只看結束碼。
- 429 的錯誤本文不會出現在輸出，只看到 `provider or subtask request failed`。要判斷是否該換 provider，用 `ocr.llm-retry-report/v1`，看每個失敗請求最後是否都是 429。quota 用盡與持續限流在這裡分不出來。
- 取消時只向 native child 送一次 SIGTERM。對整個 process group 送，外層 shim 會再送一次，stdout 的 JSON 會遺失。

## 升級

- 1.13.8 移除 `--tools`；1.13.13 的程序名稱是 `opencodereview`，CLI 仍是 `ocr`。
- 先用 `npm install --prefix <scratch> @alibaba-group/open-code-review@<ver>` 裝新版重播既有案例，不動全域安裝。測試用隔離的 HOME 與 `OCR_NO_UPDATE=1`。
- 走 OpenAI 相容 gateway 時設 `OCR_USE_ANTHROPIC=false`，避免請求送到 `/v1/messages` 而得到 404。

## ChatGPT 登入檔

- 位置固定在 `$HOME/.opencodereview/auth/chatgpt`，沒有獨立的路徑環境變數。不要替每個 job 複製 token，refresh 換新會互相蓋掉；讓各 job 的隔離 HOME symlink 到同一個持久目錄（目錄 0700、檔案 0600）。每台主機用自己的 host ID。
- `--provider chatgpt` 仍需要該 HOME 的 `config.json` 含 `providers.chatgpt: {}`。
- `subscription_sharing_usage_limit_exceeded` 可能是應用層上限，不代表整個方案用完。

私人細節：用 `qmd.sh --private` 搜尋「自動審查服務 維運 引擎」。
