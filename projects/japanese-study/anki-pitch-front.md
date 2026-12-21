---
title: Anki 日文題面先顯示既有高低音標記
scope: projects/japanese-study
status: verified
updated: 2026-12-22
---

## 現行顯示規則

- 第一、二冊共用「大學日語單字・中文日文雙向」筆記類型。日文 → 中文卡在未翻面時，假名顯示原有高低音線與降調箭頭；中文仍於翻面後顯示。
- 背面的漢字、完整詞性與必要用法繼續保留。
- 原表未標音調的 30 筆維持原樣，不猜填、不額外補音調（使用者 2026-10-12 確認）。這是本次顯示調整的界線。

## 修改範本與接續

- 只更新日文 → 中文的正面範本與其 CSS，沿用「補充」欄已有的 `.pitch` 標音圖；題面容器隱藏其他補充內容。不更改任何筆記欄位。
- 正面範本保留 `{{#假名}}` 條件，使用 `.pitch-question` 容器。CSS：`.pitch-question>:not(.pitch){display:none}.pitch-question>.pitch{font-size:inherit}`。
- 修改前先做原生 collection 備份。
- 改範本時，要確認筆記、卡片 ID、複習排程、複習紀錄、牌組設定與其他筆記類型不變，中文 → 日文題面與答案內容也保留。
- 檢查題面時，以 390px 寬、明暗兩種模式渲染。
- 同步後，重新開啟並讀回範本與 CSS，確認仍保留。手機端同步及實體手機顯示仍未驗證。
- 證據位於 `<user-documents>/Codex/2026-10-12-anki/verification.json`、`after-model.json`、`日文題面標音預覽.png` 與 `backup/`。後續從目前 live collection 接續；不要重新匯入舊 APKG 或重跑舊產生腳本，否則會覆蓋範本與排程。
