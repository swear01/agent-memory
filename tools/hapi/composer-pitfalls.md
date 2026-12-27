---
title: "HAPI 輸入框的陷阱：Undo、附件與拖放、注音打到一半消失、語音聽寫漏字"
scope: tools/hapi
status: active
updated: 2026-12-28
tags: [hapi, web, composer, draft, attachment, drag-drop, dictation, voice, ime, elevenlabs, deepgram, assistant-ui]
---

# HAPI 輸入框的陷阱

送出、取消與 Steer 的規則見 [訊息送出契約](durable-message-delivery.md)。

## 草稿

- 受控 textarea 用程式插入的文字，瀏覽器原生 Undo 還原不了。要自己做這一步的 Undo／Redo，並在真瀏覽器驗證；最小範例會誤導。

## 程式插入文字

- **插入後立刻送出會漏字。** assistant-ui 的 store 晚於 React state 更新，先 `setText` 再改狀態時，狀態會先畫出來；`flushTapSync` 包住 `setText` 也沒用。`handleSend` 又會用 `flushSerializedText()` 把編輯器的舊內容寫回去。要等 `useAuiState` 讀到的文字真的變成預期內容再送。
- **延後送出時記下按下當時的整份草稿**（文字、附件順序、排程、scratchlist、使用者編輯次數），只有等於「當時草稿＋插入文字」才送，否則留在輸入框。逐項補條件會一直漏。
- **輸入法組字中，外部改 `value` 會清掉打到一半的字**：`RichComposerInput` 在組字期間不回報文字，重建 DOM 時就沒了。由呼叫端標明是附加，保留到 `compositionend` 再接上；只比對開頭相同會把「換掉草稿」誤認成附加。
- 驗證要用真的 `HappyComposer` 加 `useExternalStoreRuntime` 跑 Chromium，同步的假 store 測不出上面三點。組字用 CDP `Input.imeSetComposition`，錄音用 `--use-fake-ui-for-media-stream --use-fake-device-for-media-stream`。點不到輸入框時，先看是不是新功能提示框擋住，改用 `focus()`。

## 附件與拖放

- 新增附件入口（例如 drag-drop）時，沿用按鈕與貼上已有的 `pendingSchedule` 限制，否則會送出 backend 禁止的「排程加附件」。限制放在共同入口；停用時 overlay 與游標也要顯示停用。
- 只在辨識出 `Files` payload 後才呼叫 `preventDefault`，保留拖曳文字的原生行為。附件停用時仍要阻止瀏覽器直接開啟拖入的檔案。
- assistant-ui 0.15.21 的 `addAttachment()` resolve 時，`useAui` 的 snapshot 仍可能是 `running`。立即改草稿要從同一 composer runtime 核對 `File`、狀態與非空 `path`；空的 `flushTapSync` 沒用。測試用暫停的上傳回應，分別驗回應前、成功後與被拒後的草稿。

## 語音

- 語言不符或按鈕停用時，先分清是 Dictation 還是 Voice Assistant：兩者的 hook、provider 和鎖不同（Voice Assistant 的 `isSending` 鎖不在 `useDictation`），在一邊重現不能驗證另一邊。再核對標準／即時模式、送出的語言欄位與回傳文字。
- 連線中的 Dictation，鍵盤 Enter、滑鼠、觸控都要各自能完成 Stop 與 Send。
- 語音送出要分開 live 空草稿與 unmounted composer；清掉又打相同文字算新草稿，用 session revision 加文字比對。延遲送達前重查最新 session 與 permissionMode。
- **即時模式講久了自己結束、後半段不見**：ElevenLabs 用 `CommitStrategy.MANUAL` 時，服務端仍會自行 commit（[官方文件](https://elevenlabs.io/docs/eleven-api/guides/how-to/speech-to-text/realtime/transcripts-and-commit-strategies)寫約 36 秒）。第一個 `committed_transcript` 不等於錄音結束，要累加到自己按停止之後。
- Deepgram 送出 `Finalize` 後[不保證](https://developers.deepgram.com/docs/finalize)會收到 `from_finalize: true`，剩餘音訊很少時尤其如此。等不到時要用已收到的文字，不能當成失敗。
- `useScribe` 某些版本會在 unmount 時自行關連線，finalization 要有明確擁有者與 timeout。

## Codex 提問卡片沒有 Dismiss

Dismiss 只出現在非阻塞問題（`isBlocking === false`，[#2322](https://github.com/tiann/hapi/pull/2322)）。阻塞式問題只能按 Stop（只讀過原始碼）。
