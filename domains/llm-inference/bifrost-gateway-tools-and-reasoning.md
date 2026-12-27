---
title: "Bifrost 加自架推論引擎：reasoning_effort_not_supported、空白回答與 tool 執行"
scope: domains/llm-inference
status: active
updated: 2026-12-28
---

- **空白回答被算成拒答。** 正文空白但 reasoning 寫到 token 上限（`finish_reason=length`）是截斷。一般維運請求可設 `reasoning_effort: "none"` 或 `low`；Qwen3.8 曾在唯讀小請求上用完 4,096 tokens。
- **`reasoning_effort_not_supported`。** 可用層級由載入的 chat template 決定（曾見只收 `none|minimal|low|medium`，xhigh／max 被映射成 high 後拒絕）。Pi 的 `~/.pi/agent/models.json` 要設 `reasoning: true`、`thinkingLevelMap`（不支援的層級為 `null`）與 `compat.requiresReasoningContentOnAssistantMessages: true`。回傳欄位是 `message.reasoning`，replay 時補空字串，否則可能 400。
- **NInfer 解析 tool call 但不執行工具**，直接打它沒有 Web Search。
- **Bifrost Agent Mode**（v1.4.0-prerelease1 以上）可接 MCP server，自動執行 `tools_to_auto_execute` 內的工具；只支援 non-streaming。MCP Gateway Mode 的 client-side loop 限制不適用於它。
- **暫停推論服務讓出 GPU。** 同時有 systemd unit 和 `restart=always` 的容器時兩邊都要處理：disable unit、stop 容器、`docker update --restart=no <container>`。恢復後用 `nvidia-smi` 看顯存佔用，再查 `/v1/models`。

私人細節：用 `qmd.sh --private` 搜尋「NInfer」。
