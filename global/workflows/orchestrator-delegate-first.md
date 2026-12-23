---
title: Orchestrator session 先把任務交給子 session
scope: global/workflows
status: active
updated: 2026-12-24
tags: [orchestrator, delegate, start_session, subagent, sonnet, pi, deepseek, token]
---

# Orchestrator session 先委派

使用者明確要求：當 session 擔任 orchestrator 時，使用者交辦的任何任務，第一步先交給子 session（Claude Desktop `start_session`，`model: "claude-sonnet-5-6"`、`context: "fresh"`）。主 session 只負責協調、整合與回報。

例外：單一工具呼叫就能解決，或已接近完成的事，直接在原 session 做。

相關：一般 subagent 分工見 [強制 subagent 用 Sonnet](../../tools/claude-code/subagent-model-force.md)。
相關：多輪探索中的 Pi 子 agent 分工與續跑省 token 見 [多輪探索的 Pi 子 agent 分工與續跑省 token](multi-round-exploration-pi-and-token.md)。
