---
title: 讓 agent 編輯線上 Google Slides：直接改原 deck，不要匯入 pptx
scope: tools/google-slides
status: active
updated: 2026-12-28
tags: [google-slides, google-drive, connector, batchUpdate, pptx]
---

# 讓 agent 編輯線上 Google Slides

- **不要先做 pptx 再匯入。** 選「保留原始主題」會帶進外來主題。用 Slides connector 的 batchUpdate，以原 deck 自己的 layout 新增頁面。Drive connector 不能編輯投影片內容。
- **`requiredRevisionId` 過期。** 別人同時編輯時會報 revision 錯誤。曾有一次報錯但修改其實已套用，重試前先重讀該頁，否則會重複插入。
- 用開頭 tab 表示階層時，曾有一次 tab 以文字留在 bullet 裡，插入後讀回檢查。
- 新表格的文字預設為 Arial，要明確設成 deck 的字型。
- 公開連結的 deck 不必登入就能匯出成 pptx，再轉成圖逐頁看外觀。
- **Drive 顯示已連線，呼叫卻回 `requires authentication`。** 同帳號的 Calendar 等 connector 正常時，就是 Drive 自己的授權過期，到 connector 設定中斷後重新連線。
