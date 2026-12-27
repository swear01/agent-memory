---
title: "Gemini API key：AI Studio 免費層與 Vertex 付費的差異"
scope: tools/llm
status: verified
updated: 2026-12-28
---

# Gemini API key：AI Studio 免費層與 Vertex 付費的差異

- AI Studio 免費層用不綁 billing 的 project。`gemini-2.5-flash` 對新用戶已 404，可用 `gemini-flash-latest`；Vertex express 端點沒有這個別名（404），要寫具體版本。
- billing 帳號對 Gemini API 是 Prepay 時，餘額 0 會讓該帳號下所有 project 的 AI Studio key 回 402 `prepayment credits are depleted`；也曾只在 embedding 的 429 內文看到這句，所以遇到 429 要讀 response body，解除後分別重試 embedding 與 completion。Google Cloud 贈金只走後付費側（Vertex）。
- Vertex API key 沒綁 service account 回 401 `API keys are not supported by this API`；`--service-account` 只能在 `gcloud services api-keys create` 時給。新 IAM 角色要等幾分鐘，之前回 403 `aiplatform.endpoints.predict denied`。key 限定 `aiplatform.googleapis.com`。
- google-genai SDK 在 `GOOGLE_API_KEY` 與 `GEMINI_API_KEY` 並存時優先用前者。要用 Vertex 時只在該指令給 `GOOGLE_GENAI_USE_VERTEXAI=true GOOGLE_API_KEY=...`。
- zsh 的 URL 寫 `${m}:generateContent`，`$m:g…` 會被當修飾符。
- `gemini-helium`（`gemini-4-helium` 404）只在 global：`.../v1/projects/<project>/locations/global/publishers/google/models/gemini-helium:generateContent`；express 端點路由到區域而 404。thinking 吃 `maxOutputTokens`，長文審查 32k 曾截斷，給 65535 或拆題。（2026-12-19 實測）
- 要硬性禁止某些模型花錢：把配額 `GlobalGenerateContentInputTokensPerDayPerBaseModel` 對該 `base_model` 設 0，之後回 429 `Quota exceeded for …`；這種 429 不要重試。恢復用 `gcloud beta quotas preferences update` 改回 -1。不要把無 dimension 的預設設 0，會波及未列出的模型。新模型要補設。

私人細節：用 `qmd.sh --private` 搜尋「Gemini key」。
