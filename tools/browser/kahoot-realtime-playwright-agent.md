---
title: "Kahoot 即時自動作答：本機 Playwright + 快速外部 LLM API 實戰紀錄"
scope: tools/browser
status: active
updated: 2026-12-07
---

# Kahoot 即時自動作答：本機 Playwright + 快速外部 LLM API

## 架構選擇（為何不用內建 browser subagent 跑現場局）
- **內建 browser subagent**：即使改用 `page.ariaSnapshot()`（~19 ms）＋精簡 JSON 解析，每次讀題仍須經代理模型回合與截圖／HUD 產生，來回固定延遲約 **10–15 秒／題**，超過現場主持人控場的短計時題。
- **本機 Playwright + 外部 LLM API（`httpx` HTTP/2 長連線預先暖機）**：從題目出現到完成點擊／送出可壓到 **0.4–1.6 秒**。
- macOS 可直接用 `uv run --with playwright --with "httpx[http2]"` 搭配 `/Applications/Chromium.app/Contents/MacOS/Chromium` 啟動，無需額外下載 Playwright Chromium。

## Kahoot DOM 實測細節
- `https://create.kahoot.it/solo?...` 會直接重導向至頂層 `https://kahoot.it/solo?...`（非跨網域 iframe）。
- 頁面第一個 `h1` 可能是空字串；題目文字需取非空的 `[data-functional-selector="block-title"], main h1, h1, h2`。
- 選項按鈕使用 `[data-functional-selector^="answer-"]`；`[data-functional-selector="nano-next-button"]` 在題目作答期間也會存在於 DOM（帶 `aria-hidden="true"`），點擊前須檢查 `aria-hidden !== "true"` 且僅在已作答後切換。
- 現場 `/answer/result` 頁面有一個可用的 `"開啟反應選單"` 按鈕，輪詢新題目時需以 `form` 內含未停用的選項／輸入框／滑桿為準，不可只看頁面上是否有 enabled button。
- 倒數秒數與剩餘字數不出現在無障礙樹（`ariaSnapshot`）中。

## 實測可用的快速模型與 API 參數（2026-11）
- **Anthropic (`ANTHROPIC_API_KEY`)**：
  - `claude-haiku-5-5`：預設開啟 thinking 約 **1.61 s**（暖機 HTTP/2 長連線後約 **0.59–0.81 s**）；thinking 共用 `max_tokens`，建議設 `max_tokens >= 4096` 避免 JSON 被截斷。設 `thinking: {"type": "disabled"}` + `temperature: 0` 約 **1.18 s**（開啟 thinking 時不可傳 `temperature`）。
  - `claude-opus-5-5`：不支援 `thinking.type="disabled"`，須用 `thinking: {"type": "adaptive"}` + `output_config: {"effort": "low"}`，實測約 **1.09 s**。
  - `claude-sonnet-5-5`：關閉 thinking 須用 `thinking: {"type": "between_tools"}`，實測約 **1.57 s**。
  - 傳輸層：`api.anthropic.com` 未開放 HTTP/3（無 `alt-svc: h3`）；`api.groq.com` 雖有 `alt-svc: h3`，但 `httpx` HTTP/2 長連線暖機後已貼近 RTT + TTFT 下限。
- **Groq (`GROQ_API_KEY`)**：
  - `openai/gpt-oss-120b`（`reasoning_effort: "low"`，`response_format: {"type": "json_object"}`）：單題實測約 **0.65–0.77 s**（端到端 4 題平均 **657 ms**）。
- **OpenAI (`gpt-6.2-sol` / `gpt-6.1-terra` / `gpt-6-luna` / `gpt-6.2-astra`)**：
  - `gpt-6.2-sol` 支援 `reasoning_effort: low | medium | high | xhigh`（傳 `none` 回 HTTP 400）及 `image_url` Vision；單題實測約 **2.08–2.59 s**。
  - Fast mode 需傳 `service_tier: "priority"`（`gpt-6.2-sol` 與 `gpt-6.1-terra` 皆實測回傳 `served_tier="fast"`，分別約 **1.63 s**／**1.08 s**；若切換到不支援 `priority` 的模型回 HTTP 400 時自動移除該欄位重試）。
  - 帳號最新線別：`gpt-6-luna`（1.69 s）、`gpt-6.1-terra`（0.96–1.70 s）、`gpt-6.2-sol`、`gpt-6.2-astra`（2.36 s）。
- **本機 DeepSeek Gateway (`127.0.0.1:35001/v1`，marker key `local-gateway`)**：
  - `deepseek-flash`（served `deepseek/deepseek-v4.1-flash`）支援 `reasoning_effort: "low"` 與 `response_format: {"type": "json_object"}`，單題實測約 **0.95 s**；因會輸出 `reasoning_content`，`max_tokens` 須設 `>= 2048`。若用於 Brave MV3 擴充，API 呼叫須放進 `background.js`（避免頁面 Mixed Content / Brave Shields 攔截）且嚴禁頂層 `await`。

## `swear01/kAIhoot`（fork 自 `Gavri-dev/kAIhoot` v3.5.0）實戰限制與修補（2026-11-30）
- **Canonical fork**：維護於 GitHub `swear01/kAIhoot`（本機 Brave 載入位置 `<home>/Downloads/kAIhoot`，與 `API · openai hapi` 憑證搭配）；下拉選單保留各線最新模型並透過 `upgradeModelId()` 自動將 `gpt-6-sol`、`gpt-6.1-sol`、`gpt-6-astra`、`gpt-5.6-*` 升至對應新版，popup 內含 `Fast mode`（`service_tier: "priority"`）開關。
- **觸發邊界**：`kAIhoot` 透過 `injected.js` 攔截 WebSocket 運作；`/solo` 單人局無 WebSocket（`ws_count = 0`），不適用 WebSocket 觸發。未登入從 `play.kahoot.it` 開局時，部分測驗會跳 `allow_guest=0` 的 `login-signup-no-guest` 登入牆。
- **繁中自動提交漏點**：`content.js` 的 `clickSubmitButton()` 與 `injected.js` 的 `findSubmitButton()` 原版僅比對英文 `submit / confirm / done / check`，導致繁中版 Kahoot（按鈕為 `提交`）多選與簡答題無法自動送出；補入 `提交 / 送出 / 確認` 並於 `fireMultiClick()` 先檢查 `aria-pressed !== "true"` 再點提交。
- **多選題準確率與解析修補**：`answerMultiSelect()` 原設 `maxTokens: 120` 易被 reasoning 耗盡而退回單選 fallback，改為 `maxTokens: 1000`（含重試與 Vision 多選）；`parseMultiSelectResponse()` 原僅認冒號且會將 `1. NO` 誤抓為 YES，改為支援 `: / . / ) / -`、Markdown 粗體與 `NO` 否定過濾，並修正 `fuzzyScore()` 單 token 中文子字串比對。經 `npm test`（46/46）與獨立 Brave + `gpt-6.2-sol` + 模擬 WS／繁中 DOM 端到端測試（`multiple_select_quiz`、`open_ended`、`slider`）全數通過。

## `swear01/kAIhoot` 自動作答修正與實機協定（2026-12-07，fork PR #1、#2）
- **設計決定（使用者明講）**：答案以偽造的 WebSocket 封包為準，Kahoot 頁面只負責同步顯示已送出的狀態；不要改成「操作頁面再按按鈕」當主要送出方式，也不要重構，只做小改。使用者說「統一」「沒同步」時，先原話確認指的是畫面顯示，不要自行擴大成改架構。
- **實機驗過的協定（私人場、手動送封包）**：作答封包是 `/service/controller`、`data.id: 45`、`content` 為 `{"type":"quiz","choice":2,"questionIndex":0}` 或 `{"type":"slider","choice":1945,"questionIndex":3}`；伺服器回覆是同一個訊息 `id`、`channel: "/service/controller"`、`successful: true`。同一題先到的作答封包才算數，後到的也會回 `successful: true`，但不改答案也不改分數。所以「先送封包、再點按鈕讓頁面進到已傳送答案」不會變成另一個答案，不需要擋頁面自己送的第二個封包。簡答題（`open_ended`）的封包形狀沒抓到，仍只走頁面輸入。
- **排序題（jumble）**：模型回自由文字時常用「→」或逗號把整句選項串起來，`computeTileOrder` 要求完全等於選項相接就會回 `null`，狀態停在 `Can't map answer to tiles`。修法是 prompt 把選項編號、要模型只回順序（如 `2,4,1,3`），答案再從選項本身組回。`computeTileOrder` 有三份副本（`scripts/core/matching.js`、`scripts/content-matching.js`、`scripts/injected.js`）必須一起改；第一輪比對只能去掉空白，去掉連字號會讓只有 `-` 的選項消失。
- **驗證方式**：`npm run test:browser` 用 headless Chromium 把擴充功能真正的 content／page script 載進模擬的 Kahoot 頁面（模擬 WebSocket、繁中 DOM），斷言看模擬伺服器收到的封包與頁面記錄到的點擊，不看擴充功能自己的狀態文字；`--scripts <另一個 checkout>/scripts` 可拿同一套測試去跑舊版對照。要連真實模型時用 `vault run OPENAI_API_KEY='API · openai hapi' -- node tests/browser/run.mjs --real-model --only real`。排序題這類問題出在真實模型回覆的格式，假回覆測不出來。
- **判讀實機實驗畫面**：實驗用的 Chromium 會開第二個陪跑玩家，整場不作答，畫面是「時間到」、0 分；先查封包紀錄裡各玩家送出的作答封包數，再判斷是不是擴充功能沒答。
- **尚未驗證**：擴充功能本身沒有在 Brave 的真實遊戲裡跑過；多選、簡答、圖釘只在模擬頁面測過。圖釘的 `Pin: auto-place` 預設關閉，預設只顯示建議位置、不送出。
- **回饋上游**：`Gavri-dev/kAIhoot` PR #2，來源分支 `swear01:upstream-auto-answer-fixes`（從 `upstream/main` 切出，不含 fork 專屬的模型清單、Fast mode、繁中修改）。使用者同意只發一個 PR、把各 bug 的重現寫進說明，不另開多則 issue；公開發出前先給使用者看草稿並取得同意。
