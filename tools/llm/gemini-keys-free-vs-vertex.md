---
title: Gemini key：免費 AI Studio key 與 Vertex 付費 key 分開放
scope: tools/llm
status: verified
updated: 2026-12-23
tags:
  - gemini
  - vertex
  - billing
  - secrets
---

`~/.secrets`（本機與 fleet 的 Linux 機器）有兩把 key：

- `GEMINI_API_KEY`：免費層。AI Studio project Gemini Free Key（`gen-lang-client-0302041038`），**不綁 billing**，key `devKEY1` 只限 `generativelanguage`。模型寫 `gemini-flash-latest`；`gemini-2.5-flash` 對新用戶已 404。
- `VERTEX_API_KEY`：**只准用於生圖與語音模型（例如 `gemini-nano-banana-3`、TTS），不准呼叫一般 LLM**（使用者 2026-12-23 決定，額度留給 VM）。文字、程式審查、PDF 審查改用訂閱或免費 key。一般 LLM 已用配額在伺服器端關閉，見下方；看到 429 不要重試或調回配額。付費，吃每月 $10 Cloud 額度。project `antigravity-credit-test-517415`，key `vertex-paid` 只限 `aiplatform.googleapis.com`，綁 service account `vertex-key`（`roles/aiplatform.user`）。用 express 端點 `https://aiplatform.googleapis.com/v1/publishers/google/models/<model>:generateContent`，header `x-goog-api-key`。Vertex 沒有 `gemini-flash-latest` 這種別名（回 404），要寫具體版本，例如 `gemini-nano-banana-3`。

踩過的坑：

- billing 帳號 `013C9E-…` 對 Gemini API 是 **Prepay**；餘額 0 時該帳號下所有 project 的 AI Studio key 都回 402 `prepayment credits are depleted`。Cloud 的 $10 額度只走後付費那側（Vertex），所以付費 key 要用 Vertex，不能在 AI Studio 另建。舊 key 所在的「Swear Paid」project 就是這樣廢掉的，已於 2026-12-23 刪除。
- Vertex API key 沒綁 service account 時回 401 `API keys are not supported by this API`；`--service-account` 只能在 `api-keys create` 時給，不能 update。新綁的 IAM 角色要等幾分鐘才生效，之前回 403 `aiplatform.endpoints.predict denied`。
- 變數不要叫 `GOOGLE_API_KEY`：google-genai SDK 兩者都在時優先用它，會蓋掉免費 key。要用 Vertex 時在指令裡給 `GOOGLE_GENAI_USE_VERTEXAI=true GOOGLE_API_KEY=$VERTEX_API_KEY`。
- agy 走 Pay As You Go 時日誌是 `authMethod=gcp, quotaProject=antigravity-credit-test-517415`，跟這兩把 key 無關。
- fleet 同步：zeus/mazu/athena 與 cthulhu/valkyrie 是 NFS 共用 home，oracle 獨立；swop、inari、utux 沒有 `.secrets`。zsh 裡 URL 寫 `${m}:generateContent`，`$m:g…` 會被當成修飾符。
- 「helium」在 Vertex 的模型名是 `gemini-helium`（`gemini-4-helium` 404）。它只在 global：`https://aiplatform.googleapis.com/v1/projects/antigravity-credit-test-517415/locations/global/publishers/google/models/gemini-helium:generateContent`；express 端點會路由到 asia-east1 而 404。`gemini-4-neon` 兩邊都有。PDF 審查時 thinking 會吃 maxOutputTokens，32k 曾被截斷，給 65535 或拆題送。（2026-12-19 實測）
- 症狀：Vertex 的 LLM 回 429 `Quota exceeded for …global_generate_content_input_tokens_per_minute_per_base_model`，生圖與 TTS 正常。這是刻意設定：配額 `GlobalGenerateContentInputTokensPerDayPerBaseModel` 對各 LLM 的 `base_model` 設為 0（preference id 以 `block-llm-` 開頭）。只在使用者要求時恢復，用 `gcloud beta quotas preferences update` 把值改回 -1。錯誤訊息會寫出實際的 `base_model`，新模型上線後要補設；`gemini-3.1-pro-preview` 目前擋不到，仍不准用。不要把預設（無 dimension）設為 0，生圖模型未列在清單，可能一起被擋。
