---
title: Claude API key 列模型回 HTTP 400：缺 workspace header
scope: tools/anthropic
status: active
updated: 2026-12-28
tags: [anthropic, api-key, credentials]
---

- **模型清單回 HTTP 400。** identity-linked key 需帶 `anthropic-workspace-id` header；不屬於該 workspace 的 key 不要帶。Python SDK 要明確提供這個 header，不能從 CLI 的環境變數行為推定。
- 批次程式明確指定要用哪把 key，不要依賴繼承的 `ANTHROPIC_API_KEY`，避免算到別的帳號。

互動式 Claude Code 被 API key 蓋過訂閱時，見 [訂閱入口](claude-subscription-launcher.md)。

私人細節：私人庫 `tools/anthropic/claude-subscription-launcher.md`
