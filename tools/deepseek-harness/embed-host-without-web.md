---
title: 把 DeepSeek Harness（dsh）當後端嵌入其他程式：不啟動網頁、接線與事件陷阱
scope: tools/deepseek-harness
status: active
updated: 2026-12-28
tags: [deepseek, dsh, harness, acp, embedding, websocket]
---

# 把 DeepSeek Harness（dsh）當後端嵌入其他程式

以下在 `@deepseek-ai/*` `0.1.0-rc.6`（2026-08）實測。這是 rc 版，升級後先重驗。

## 只啟動後端

- 官方網頁也只是 RPC client：HTTP `POST /api/<endpoint>`（endpoint 在路徑，不在 body）加 WebSocket `/api/events.mux`、`/api/events.host`。跨程序的契約在 `@deepseek-ai/dsh-host-apiproxy/api`；`dsh-api-remotes` 只供同一程序內使用。
- 用 `dsh --profile web --patch <overlay>.yml --port <port>` 拔掉網頁：`web-runtime` 與 client 類的列（`modules`、`client-hmr`、`locale`、`ui-theme`、`api-remotes`、`client-runtime`、`cordis-client-runner`）設 `disabled: true`；`connection` 必須保留，並改成 `inject: []`、`trustedHosts: []`。
- 驗證：`GET /` 回 404，`POST /api/host.describe` 正常，events WebSocket 連得上。
- 拔網頁省不到 5% 記憶體。每個 host 約 190 MB，啟動 8–12 秒，多半花在載入 plugin。
- **host 要用 node 執行。** 用 Bun 會因 node-pty 的 NAPI 崩潰。測試框架可能剛好用 node，測試全過而實際執行才壞，不要用 `process.execPath` 決定執行檔。
- `host.describe().version` 是內部版號（`0.0.1`），不是 npm 版號。

## Session

- `session.create` 帶既有 `sessionId` 就是恢復，換 host 程序後歷史仍完整。同 id 配不同 cwd 會回 `session-conflict`。
- 沒有 rewind API。「回到過去」是 `session.fork({ atSeq })`，要自己存「訊息 → event seq」對照。
- model 清單要有 session 才查得到。新 session 的目前 model 可能是空的，effort 選項要退回 catalog 的 current model，否則選單不出現。

## 事件

- **回覆顯示兩次：** 文字在 `block-end` 出現一次，`assistant/message` 又帶一次完整內容。逐 block 比對，只補沒有 `block-end` 的部分。
- projection（權限預設等）只在變更時推送，新 session 收不到。訂閱成功後從 history 尾端抓一次，之後逐欄合併；整包取代會蓋掉缺少的欄位。
- 重連順序：兩條 WebSocket 都 attach → 收到 subscribed → 緩衝新事件 → 補抓缺口 → 重播 → 才轉為即時。先補抓再 attach 會漏事件。

## 內建模式的名稱

四個 preset 的 id 是 `standard`、`code`、`minimal`、`cordis`，設定檔裡的名稱是中文。官方網頁對 `trust: 'system'` 的 preset 用 id 查翻譯，使用者自建的才直接顯示名稱。照這個規則做，不要改 runtime 的 `preset.yml`，重裝就會還原。

## ACP 路線

官方 `@deepseek-ai/dsh-acp` 當時偏自動化用途：有新建 session、prompt、文字輸出、取消、一次性權限，沒有 resume、fork、歷史或 model 選擇。

私人細節：私人庫 `projects/hapi/deepseek-harness-integration.md`
