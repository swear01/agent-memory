---
title: Daily Research selection timeout and gateway session affinity
scope: projects/routine
status: active
updated: 2026-12-21
---

- A successful gateway `GET /v1/models` confirms the tunnel and model listing. Check the matching `POST /v1/chat/completions` on the gateway to diagnose live inference.
- For the selection failure on 2026-11-27, the keyword request returned 200. The next request reused that provider through CLIProxyAPI session affinity and the gateway recorded 499 at the client's 180-second deadline. This establishes where the request stopped. A 499 gives no upstream error response. In the GitHub log, route messages printed before the tunnel step can be unit-test fixtures.
- Retry only the timed-out paper-selection inference, once, before publishing. Send a fresh UUID in both affinity headers so CLIProxyAPI can select a provider again. Keep the new session for report generation after a successful retry. A whole-job retry after publishing can repeat Discord delivery or the seen-list update.

## 2026-12-12 query-generation timeout (run 48973923062)

- The job died 60.7 s after the Python step started: `generate_daily_queries` → `llm_generate_queries_with_deepseek` → `deepseek_chat(timeout=60)`. Query generation is the first model call, so nothing was published. Only paper selection had `retry_on_timeout` (#16), so a single stall still fails the whole day.
- Oracle `deepseek-gateway.service` log (`~/.local/log/deepseek-gateway.log`, UTC, never rotated) shows the chain: 12:25:11 `command-code-3` returned 400 `insufficient credits` → `force_cooldown` for 60 s; 12:25:12 the gateway rebound the same request to `opencode-1`; `opencode-1` emitted nothing; 12:26:11 the gateway logged `499 | 59.934s`. So the request reached the gateway and one upstream stalled — not a tunnel or auth failure.
- Do not read client timeouts off the Actions log without `PYTHONUNBUFFERED=1`: Python block-buffers stdout to the pipe, so all runtime lines land together at process exit with one timestamp. Compare step-start and traceback timestamps instead.
- Gateway config facts (from `cliproxy.yaml`): round-robin over 6 upstreams for `deepseek-flash`, `session-affinity-rebind-on: any`, `request-retry: 0`, `max-retry-credentials: 8`, `transient-error-cooldown-seconds: 60`, and `insufficient credits` → `continue-and-cooldown`. One creditless upstream therefore returns 400 and cools down for 60 s, then becomes eligible again on a loop; the fallback it hands off to can be a slow or stalled one.
- Latency is not provider-specific, so do not blame Command Code. The hazard is a multi-minute completion on whichever provider the session is pinned to, not one slow vendor.
- The gateway sends no `X-Gateway-Active-Endpoint`; the only per-request id is `X-Cpa-Trace-Id`. Provider attribution has to come from the `selector.go` session-affinity line with the same trace id.
- Session affinity pins every call of one job to the same provider: the 2026-12-12 dry run logged `cache hit` on all three model calls, all `opencode-2`. One slow pin therefore sets the latency of the whole run, and only a fresh session UUID (the retry path) re-routes.
- A provider that stalls (no bytes, no error) never cools down: cooldown keys off upstream errors, while the client cancel shows up only as a 499 at the gateway. `opencode-1` therefore stayed in rotation after 2026-12-12. Cache-miss/round-robin is per new session id, so a retry with a fresh UUID is the only way to escape a stuck binding from the client side.
- **2026-12-13：client 改成串流。** routine 的模型請求現在送 `stream: true` 並解析 SSE；`deepseek_chat` 每次成功嘗試印 `first=`（第一個幀）、`ttft=`（第一個 content token）、`total=`。實測差別（同一 gateway、同一長 prompt）：`stream:false` 首位元組 25.28s＝總時間 25.28s（gateway 緩衝到生成完），`stream:true` 首位元組 5.68s、總時間 31.54s。CLIProxyAPI 對串流請求回 `Content-Type: text/event-stream`，並以 `data: [DONE]` 收尾。
- **timeout 的語意因此要分開講。** `urlopen(timeout=…)` 是 socket 的 per-read 上限：串流下它只擋「停止供資料」，慢但持續有 token 不會被殺；另設單次總預算（預設 timeout×2）擋滴不完的流。完成判定接受 `[DONE]` 或非 null `finish_reason`；完全沒有 data frame 視為永久失敗（`RuntimeError`，不重試），有 frame 但沒完成才算 `TimeoutError`（可重試）。
- **不要為了保住測試 fixture 而在 production 留相容分支。** 正解是讓 client 只走 SSE、把 fixture 改成 `data: {...}`，程式反而更短、review 一次收斂。
- selection 的 163 秒差距全是 reasoning 幀——位元組一直在流動，所以 idle timeout 不會觸發，這也是舊的 180 秒「總時間」預算會誤殺的原因。
