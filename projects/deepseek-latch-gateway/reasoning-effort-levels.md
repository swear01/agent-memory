---
title: CLIProxyAPI 會改寫 DeepSeek 的 reasoning_effort；max_tokens 原樣轉送
scope: projects/deepseek-latch-gateway
project: deepseek-latch-gateway
tool: CLIProxyAPI v8.0.53 / v8.1.31
status: active
created: 2026-12-18
updated: 2026-12-18
tags: [gateway, cliproxyapi, reasoning-effort, thinking, max-tokens, command-code, opencode]
---

- **effort 指定無效。** openai-compatibility 的 model 沒寫 `thinking` 時，CLIProxyAPI 預設只認 `low/medium/high`：`none` 改成 `low`，`xhigh`/`max` 改成 `high`，`off` 直接回 400（`level "off" not supported`）。v8.0.53 和 v8.1.31 行為相同，升級不能解決。2026-12-17 記的「`reasoning_effort=none` 仍推理」就是這個原因。
- **修法是改 config，不是升級。** 在 model 上加 `thinking: {levels: [...], zero-allowed: true}`，列進去的值就會原樣送到上游（用本機 echo 上游讀回確認）。`none` 也會原樣送出。
- **v4.1 Flash 實際只有 4 檔：off < low < high < max。** 2026-12-18 直連兩個上游、streaming、每格 2 次。推理 token 數：off 0；low 約 7–9k；medium、high、xhigh 和不送 effort 都約 9–13k；max 約 17–19k。用難題時 low 約 37–45k，high/max 會用到 60000 上限。結果與 DeepSeek 官方 thinking_mode 文件一致（medium、xhigh 都對應到 high，預設 high）。levels 建議只放 `[off, low, high, max]`。
- **上游接受的值不同。** Command Code 接受 `off|low|medium|high|xhigh|max`，`none` 回 400；OpenCode Go 的 `none` 和 `off` 都接受。所以關推理要讓 client 送 `off`。
- **Command Code 非 streaming 時推理上限是 32768。** 同一題非 streaming，reasoning_tokens 剛好 32768，`finish_reason=stop`，接著給答案。streaming 時推理到 42–60k，與有沒有帶 `thinking:{type:enabled}` 無關。gateway 不會改 `max_tokens` 或 `thinking`。探測時一律用 streaming，否則會把這個上限誤當成「effort 沒效果」。OpenCode 非 streaming 的長請求曾回 `Endpoint timed out`。
- **直連上游的 Python 腳本要設 User-Agent。** urllib 預設的 UA 會被兩個上游的 Cloudflare 擋下，回 403 `error code: 1010`。改用 `deepseek-gateway/1.0` 就能通過。
- **`thinking: {type: disabled}` 關不掉推理。** template 的 `requests.payload.default` 會替 flash 補 `reasoning_effort: medium`，上游同時收到兩個欄位。
- **max_tokens 沒有 32767 上限。** gateway 把 `max_tokens: 100000` 原樣轉送。直連 Command Code 的 v4.1-flash，非 streaming 輸出到 60000、streaming 到 45000，都停在 `finish_reason=length`，剛好等於所設上限。v4-pro 收 `max_tokens` 393216 可以，400000 被拒。Anthropic 格式的 `/v1/models` 在沒設上限時回報 `max_tokens: 64000`（`DefaultClaudeMaxOutputTokens`）。
- **測試方法。** 複製 live yaml，只留一個 provider，把 `base-url` 指向本機 echo server，再對照「上游實際收到的 body」。不要拿 round-robin 的 live 35001 推斷是哪個 provider 改了參數。
