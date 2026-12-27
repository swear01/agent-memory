---
title: "HAPI 輸入框的陷阱：Undo、附件與拖放、語音聽寫"
scope: tools/hapi
status: active
updated: 2026-12-28
tags: [hapi, web, composer, draft, attachment, drag-drop, dictation, voice, assistant-ui]
---

# HAPI 輸入框的陷阱

送出、取消與 Steer 的規則見 [訊息送出契約](durable-message-delivery.md)。

## 草稿

- 受控 textarea 用程式插入的文字，瀏覽器原生 Undo 還原不了。要自己做這一步的 Undo／Redo，並在真瀏覽器驗證；最小範例會誤導。

## 附件與拖放

- 新增附件入口（例如 drag-drop）時，沿用按鈕與貼上已有的 `pendingSchedule` 限制，否則會送出 backend 禁止的「排程加附件」。限制放在共同入口；停用時 overlay 與游標也要顯示停用。
- 只在辨識出 `Files` payload 後才呼叫 `preventDefault`，保留拖曳文字的原生行為。附件停用時仍要阻止瀏覽器直接開啟拖入的檔案。
- assistant-ui 0.15.21 的 `addAttachment()` resolve 時，`useAui` 的 snapshot 仍可能是 `running`。立即改草稿要從同一 composer runtime 核對 `File`、狀態與非空 `path`；空的 `flushTapSync` 沒用。測試用暫停的上傳回應，分別驗回應前、成功後與被拒後的草稿。

## 語音

- 語言不符或按鈕停用時，先分清是 Dictation 還是 Voice Assistant：兩者的 hook、provider 和鎖不同（Voice Assistant 的 `isSending` 鎖不在 `useDictation`），在一邊重現不能驗證另一邊。再核對標準／即時模式、送出的語言欄位與回傳文字。
- 連線中的 Dictation，鍵盤 Enter、滑鼠、觸控都要各自能完成 Stop 與 Send。
- 語音送出要分開 live 空草稿與 unmounted composer；清掉又打相同文字算新草稿，用 session revision 加文字比對。延遲送達前重查最新 session 與 permissionMode。
- `useScribe` 某些版本會在 unmount 時自行關連線，finalization 要有明確擁有者與 timeout。

## Codex 提問卡片沒有 Dismiss

Dismiss 只出現在非阻塞問題（`isBlocking === false`，[#2322](https://github.com/tiann/hapi/pull/2322)）。阻塞式問題只能按 Stop（只讀過原始碼）。
