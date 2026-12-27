---
title: "Anki：正面只顯示既有欄位中的一段標記（用 CSS，不改欄位）"
scope: tools/anki
status: verified
updated: 2026-12-28
---

# Anki：正面只顯示既有欄位中的一段標記

- 想在正面只顯示某欄位中的一小段標記（例如發音標記圖），不必改欄位或另建欄位：容器只顯示目標 class。

```css
.pitch-question>:not(.pitch){display:none}
.pitch-question>.pitch{font-size:inherit}
```

- 保留欄位的 `{{#欄位}}` 條件。原資料沒有標記的筆記維持原樣，不猜填。
- 修改前用原生功能備份 collection；改完確認複習排程與紀錄沒變、反向卡正常。
- 後續從目前的 collection 接續；重新匯入舊 APKG 或重跑舊產生腳本會覆蓋範本與排程。

私人細節：用 `qmd.sh --private` 搜尋「Anki 高低音標記」
