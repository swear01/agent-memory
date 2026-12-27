---
title: HAPI 與原生 CLI 的執行中訊息交付
scope: tools/agent-collaboration
status: active
updated: 2026-12-28
tags: [agent-protocol, hapi, claude-code, codex, steer, queue]
---

訊息可以先由介面或 Hub 收下，agent 是否在本輪讀到，取決於交付意圖、後端支援和工具邊界。寫入 stdin、RPC 回覆、agent 讀入是不同時點。送出結果不明時，以原本的訊息 ID 對帳，避免重複執行。

Slopus Happy 見 [Happy 訊息交付](happy-message-delivery.md)。HAPI 的 Claude 手動 Steer 見 [訊息送出與 Steer 契約](../hapi/durable-message-delivery.md)。

## 原生 CLI

- Claude Code：工具仍在跑時按 Enter，普通文字可在工具批次完成後進入同一輪，剩餘訊息由後續輪次處理。[互動模式](https://code.claude.com/docs/en/interactive-mode#when-claude-code-sends-what-you-queued)
- Codex CLI 忙碌時，預設 Enter 可 Steer，Tab 排到下一輪。[維護者說明](https://github.com/openai/codex/issues/11530) `turn/steer` 的 RPC 確認早於原生 user message 開始。

## tiann/HAPI

- `6f7420aa6` 時 Web 一般 Send 固定走 Queue，Claude 與 Codex 已有逐則 Steer。[Web 路徑](https://github.com/tiann/hapi/blob/6f7420aa6ec87878391fa0b4535711ba04e0b0ba/web/src/lib/messageDelivery.ts#L43-L63)
- **「預設插話」由 [#2623](https://github.com/tiann/hapi/pull/2623) 處理，2026-11-29 重寫後沒有動 agent 端**：六種 runner 本來就都註冊了 `steer-queued-message`，只加 Hub 預設值，以及入佇列後自動按那個 Steer。舊版（`1ef7f1e01`、`7278fe12`）在每個 runner 加的 turn token 綁定與 queue 持鎖不在其中，不能當成上游已有的保證。
- 配套 #2684（Web 選單）、#2685（peer 回報）、#2686（iOS）、#2687（Android）疊在 #2623 上。引用前先查合併狀態與各機部署的版本。
- **新 Web 碰到舊 Hub，一般訊息整個送不出去。** 重寫版的 Web 一律送 `deliveryMode: 'default'`，舊 Hub 回 400，不會退回排隊。Hub 要先升級；iOS、Android 會先看 Hub 支不支援。
- 自動插話若在兩次 HTTP 呼叫間換輪，訊息可能插到另一輪。待審批或提問時，普通 Send 不應觸發手動 Steer 的拒絕待審批功能（[#2432](https://github.com/tiann/hapi/pull/2432)）。
- 動手改每個 runner 之前，先查 `main` 是否已有同一個能力。

### peer 訊息「插得太慢」

去程和回程分開看（`6f7420aa6`）：

- `ping_peer(auto)` 只在送出那一刻判斷一次。對方當時沒回報 `steeringActive` 就排隊，之後變得可插話也不會提升。[程式碼](https://github.com/tiann/hapi/blob/6f7420aa6ec87878391fa0b4535711ba04e0b0ba/cli/src/modules/pingPeer/pingPeer.ts#L800-L816)
- `waitForReply` 的回程固定用 `queue`，父 session 正在跑可插話的一輪也要等它結束。

## 其他 provider 的能力

查 HAPI 實際使用的協定，不能直接用原生 TUI 的 Steer 推論。

- Pi 0.58.4 起會等當前工具批次完成，但 RPC 成功早於原生讀入。[Pi 0.58.4](https://github.com/earendil-works/pi/releases/tag/v0.58.4)
- OpenCode v2 的 inbox 分開回報 `enqueued`、`delivered`；native POST 只帶訊息 ID，跨輪送出仍需驗證。
- Cursor ACP 和新版 Antigravity ACP 有手動 Steer，但要等一般回覆完成才確認，無法證明讀入邊界。[Cursor #2229](https://github.com/tiann/hapi/pull/2229)
- Copilot CLI 1.0.117 的 ACP：第二個 prompt 收到 cancelled 與 `user_abort`。[回報](https://github.com/github/copilot-cli/issues/4555)
- Kimi ACP 設定 `rejectIfBusy`（[issue](https://github.com/MoonshotAI/kimi-code/issues/2370)）；DSH ACP 限定一個 in-flight prompt。
- Grok interject 會先回覆入列，可能在原輪結束後以新 ID 跑另一個 prompt。
- Codex app-server 的驗證法：隔離 home 和本機 Responses stub，從 `thread/read` 與後續模型請求核對同輪 user item。
