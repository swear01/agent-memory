---
title: Claude Max 附的 API credits：能用在哪、連結哪個 Console org
scope: tools/anthropic
status: active
updated: 2026-12-28
tags: [anthropic, api, credits, console, claude-code]
---

2026-10-27 讀官方文件的結果，使用前重查 [API credits for Max and Team plans](https://platform.claude.com/docs/en/about-claude/api-credits-for-subscribers)。領取流程沒有實測。

- 當時 Max 5x 每月 100 美元、Max 20x 每月 200 美元，當期沒用完就失效。
- 可用在 Claude API、Agent SDK、Managed Agents，**不能付 Claude Code 的用量**；硬用會看到 `Credit balance too low`。
- 在 claude.ai 的 Settings → Billing → API credits 連結一個 Console organization。**一個訂閱只能連一個，連了之後自己不能改**，要找客服。
- 不要連共用的（公司、實驗室）org：credits 由整個 org 的 key 共用，超過的部分也可能算到該 org 帳上。先建個人 org。不綁信用卡時，credits 用完 API 就停，不會超支。
- 同一個 email 只能**建立**一個 Console org，但可以受邀加入其他 org。共用 org 若是用自己的 email 建的，個人 org 要用另一個 email 建，再邀請訂閱帳號進來並給 Admin 或 Billing 角色。這種 org 會不會出現在連結選單，未驗證。

## 跑乾淨的 prompt 實驗

- `claude --bare` 只吃 `ANTHROPIC_API_KEY`，不能用訂閱登入。
- 用訂閱的替代做法見 [claude -p 只送自己的 prompt](../claude-code/claude-p-mcp-driver.md) 與 [隔離環境](../claude-code/native-isolation-stream-usage.md)。訂閱以一般個人用量為前提，大量自動化較適合 API key。
