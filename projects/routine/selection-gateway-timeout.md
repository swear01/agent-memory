---
title: Daily Research selection timeout and gateway session affinity
scope: projects/routine
status: active
updated: 2026-12-13
---

- A successful gateway `GET /v1/models` confirms the tunnel and model listing. Check the matching `POST /v1/chat/completions` on the gateway to diagnose live inference.
- For the selection failure on 2026-11-27, the keyword request returned 200. The next request reused that provider through CLIProxyAPI session affinity and the gateway recorded 499 at the client's 180-second deadline. This establishes where the request stopped. A 499 gives no upstream error response. In the GitHub log, route messages printed before the tunnel step can be unit-test fixtures.
- Retry only the timed-out paper-selection inference, once, before publishing. Send a fresh UUID in both affinity headers so CLIProxyAPI can select a provider again. Keep the new session for report generation after a successful retry. A whole-job retry after publishing can repeat Discord delivery or the seen-list update.

## 2026-12-12 query-generation timeout (run 48973923062)

- The job died 60.7 s after the Python step started: `generate_daily_queries` → `llm_generate_queries_with_deepseek` → `deepseek_chat(timeout=60)`. Query generation is the first model call, so nothing was published. Only paper selection had `retry_on_timeout` (#16), so a single stall still fails the whole day.
- Oracle `deepseek-gateway.service` log (`~/.local/log/deepseek-gateway.log`, UTC, never rotated) shows the chain: 12:25:11 `command-code-3` returned 400 `insufficient credits` → `force_cooldown` for 60 s; 12:25:12 the gateway rebound the same request to `opencode-1`; `opencode-1` emitted nothing; 12:26:11 the gateway logged `499 | 59.934s`. So the request reached the gateway and one upstream stalled — not a tunnel or auth failure.
- Do not read client timeouts off the Actions log without `PYTHONUNBUFFERED=1`: Python block-buffers stdout to the pipe, so all runtime lines land together at process exit with one timestamp. Compare step-start and traceback timestamps instead.
- Gateway config facts (from `cliproxy.yaml`): round-robin over 6 upstreams for `deepseek-flash`, `session-affinity-rebind-on: any`, `request-retry: 0`, `max-retry-credentials: 8`, `transient-error-cooldown-seconds: 60`, and `insufficient credits` → `continue-and-cooldown`. One creditless upstream therefore returns 400 and cools down for 60 s, then becomes eligible again on a loop; the fallback it hands off to can be a slow or stalled one.
- Latency is not provider-specific, so do not blame Command Code. Measured on 2026-12-12: four trivial-prompt probes answered in 1.3–1.5 s (command-code-1, command-code-2, opencode-2, plus a command-code-3 fallback), and one earlier probe on command-code-1 took 16.1 s, an outlier. The single `200 | 3m6s` line from 2026-12-11 was one real completion on command-code-3 during an agent loop, not a probe and not a retry chain. The routine's own 2026-12-12 dry run went entirely to `opencode-2` through affinity and took 21.1 s for query generation, **2 m 21 s for paper selection (141 s of a 180 s budget)**, and 34.7 s for the report. The hazard is a multi-minute completion on whichever provider the session is pinned to, not one slow vendor.
- The gateway sends no `X-Gateway-Active-Endpoint`; the only per-request id is `X-Cpa-Trace-Id`. Provider attribution has to come from the `selector.go` session-affinity line with the same trace id.
- Session affinity pins every call of one job to the same provider: the 2026-12-12 dry run logged `cache hit` on all three model calls, all `opencode-2`. One slow pin therefore sets the latency of the whole run, and only a fresh session UUID (the retry path) re-routes.
- A provider that stalls (no bytes, no error) never cools down: cooldown keys off upstream errors, while the client cancel shows up only as a 499 at the gateway. `opencode-1` therefore stayed in rotation after 2026-12-12. Cache-miss/round-robin is per new session id, so a retry with a fresh UUID is the only way to escape a stuck binding from the client side.
