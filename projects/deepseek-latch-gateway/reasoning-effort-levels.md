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
- **修法是改 config，不是升級。** 每個 model 加 `thinking: {levels: [off, low, medium, high, xhigh, max], zero-allowed: true}`，之後 `off/low/medium/high/xhigh/max` 都原樣送上游（用本機 echo 上游讀回確認）。`none` 也會原樣送出。
- **上游接受的值不同。** Command Code 接受 `off|low|medium|high|xhigh|max`，`none` 回 400；OpenCode Go 的 `none` 和 `off` 都接受。所以關推理要讓 client 送 `off`。
- **`thinking: {type: disabled}` 關不掉推理。** template 的 `requests.payload.default` 會替 flash 補 `reasoning_effort: medium`，上游同時收到兩個欄位。
- **max_tokens 沒有 32767 上限。** gateway 把 `max_tokens: 100000` 原樣轉送。直連 Command Code 的 v4.1-flash，非 streaming 輸出到 60000、streaming 到 45000，都停在 `finish_reason=length`，剛好等於所設上限。v4-pro 收 `max_tokens` 393216 可以，400000 被拒。Anthropic 格式的 `/v1/models` 在沒設上限時回報 `max_tokens: 64000`（`DefaultClaudeMaxOutputTokens`）。
- **測試方法。** 複製 live yaml，只留一個 provider，把 `base-url` 指向本機 echo server，再對照「上游實際收到的 body」。不要拿 round-robin 的 live 35001 推斷是哪個 provider 改了參數。
