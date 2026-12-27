---
title: "HAPI 的 Peer、ACP、transcript 與 runtime 實作陷阱"
scope: tools/hapi
status: active
updated: 2026-12-28
tags: [hapi, acp, runtime, transcript, hub, codex, cursor, pi]
---

# HAPI 的 Peer、ACP、transcript 與 runtime 實作陷阱

畫面見 [ui-and-runtime-pitfalls](ui-and-runtime-pitfalls.md)，Codex 歷史重複見 [codex-duplicate-history](codex-duplicate-history.md)，SQLite 見 [bun-sqlite-iterate-misuse](bun-sqlite-iterate-misuse.md)。

## Peer 與 ACP

- 每次 intentional send 用新 UUID `localId`，同一 intent 的 native mirror 共用 ID；用內容 hash 去重會吞掉合法的重複訊息。完成要以消費該 `localId` 加對應的 ready event 判斷，單靠 thinking 或短暫 idle 會誤判。沒有 ready 的 agent（例如 [Pi](pi-turn-completion-signals.md)、[Grok 自動喚醒](grok-auto-wake-receipt-gap.md)）不能推論同樣的完成。
- **某個 ACP agent 的回覆漏字、漏數字、少換行，agent 自己的紀錄卻正確。** 共用的 `AcpMessageHandler` 預設對相鄰文字片段去重，`哈哈哈 1122` 會變成 `哈 12`。送純增量片段的 agent，要在自己的 backend 設 `delta` 模式；Kimi 就是漏設（[#2642](https://github.com/tiann/hapi/pull/2642)）。接新的 ACP agent 時，用連續重複字、重複數字和空白行各回放一次。沒有帳號也能驗：官方 CLI 指向本機的模擬模型。
- 任務離開最新頁時查 queued-state。分頁用 `invokedAt ?? createdAt`，注意同 timestamp。
- ACP advertised effort 可能在 startup 被 provider 拒絕。要報錯、發布 discovered effort，再繼續 prompt；startup 與 queued send 分開測。
- Cursor 的 `/auto-review` 只帶 permission intent，否則舊 model snapshot 會在 backend restart 後覆寫 Auto。測實際 dispatch 與最終 model。
- 從 agent 的 stderr 判斷卡住或錯誤時，先依換行組成完整記錄，因為 chunk 會切開訊息。沒有換行的尾段要在程序仍活著時就能送出，不能只在 `close` 時 flush。同一輪重試會重複印，每個 prompt 只報一次。
- **推論到一半停住、thinking 已熄、可以輸入。** 送一句「hi」分辨：上一則訊息變長，是回合結束後才到的 chunk 卡在 buffer；不變，是 agent 自己提早結束，查 `stopReason`。這個判斷法由讀程式得出，未驗證。

## 新增 Hub 端點

- **PR 加了新的 GET 端點後，`e2e/auth-network-recovery.spec.ts` 掛一整排：`Cannot read properties of undefined (reading 'map')`。** 這個 spec 的假 Hub 對不認得的路徑回通用 JSON，前端當成正常資料就崩潰。是 PR 造成的，不是 `main` 本來就紅。在 `web/src/api/client.ts` 用 schema 驗證回應，格式不對就當作沒載入。

## Transcript 與 Plan

- Live Plan 的 call/result ID 在同 turn 內穩定、跨 turn 不同，否則會重用舊卡片。
- **工具呼叫沒有描述。** Agent 給的原生 `title` 在轉成共用格式時沒保留（ACP 只拿它推導 command／path，OpenCode 只放在完成的 output）。沿事件、正規化到顯示逐層保留；不要拿工具定義的 description 或附近的 reasoning 充當。

## Runtime 與 path

- **本地 Claude session 不出現在 resume 清單。** SDK 的 metadata extraction 會在父程序設定 `CLAUDE_CODE_ENTRYPOINT`，漏到本地 child 後被當成 SDK 啟動。Spawn 時要從繼承的環境移除（只讀過程式碼）。
- Bun compiled child 的 `process.cwd()` 會解析 symlink。有明確 cwd 時用 `HAPI_INVOKED_CWD`，不要放寬 Hub 的路徑比對。
- Pi RPC delta 已排進 promise chain 時，rejection／cleanup flush 要進同一 queue 並 await，否則掉最後一段。

私人細節：用 qmd.sh --private 搜尋「HAPI fork carry 取捨」
