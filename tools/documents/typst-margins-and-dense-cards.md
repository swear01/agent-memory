---
title: Typst 排版：Pandoc 的頁邊距與字型沒生效、密排卡片被裁切或留空洞
scope: tools/documents
status: active
updated: 2026-12-28
tags: [pandoc, typst, margin, header, layout, cheat-sheet, pdf]
---

# Typst 排版的陷阱

## Pandoc → Typst：頁邊距與字型設定沒生效

Pandoc 的 margin metadata 可能沒進到產出的 Typst conf，PDF 仍用 template 的預設邊界。命令接受 metadata 或編譯成功都不代表已生效；曾連出幾版都回報已改，實際從未生效。

1. 先輸出 `.typ`，直接在裡面設 page margin 與字型，再編譯這個 `.typ`。
2. 用 `pdftotext -bbox` 看第一行文字的 x 座標：0.15in 應為 10.8 pt，0.5in 應為 36 pt。

其他失敗點：

- 用變數傳 margin 曾產生 `margin: (: ,)`，編譯報 `unexpected comma`。
- `-M header-includes=...` 被當成文字印在第一頁。粗體等設定要放進真正的 Typst header 檔。
- LaTeX 的 `\newpage` 在 Typst 後端不可靠，改用 raw Typst 的 `#pagebreak()`，再查每一節的起始頁碼。
- 不要順手換字型，只改被要求的項目。

## 密排雙欄卡片（速查表）的裁切與空洞

情境：用 Typst 把十幾張「圖＋公式＋表格」卡片排進固定兩頁 A4。

- **文字被切掉、表格列疊在一起，但編譯成功。** 卡片寫死高度又設 `clip: true`。改成自然高度。
- **左右兩張卡片之間出現空白洞。** 同一列兩張卡片高度不同。先量兩張的自然高度，再都設成較大的那個。高度差很多時，等高只是把空白移進卡片內，要改左右欄的寬度比例，或把內容搬到較短的那張。
- 每次修改都轉成 PNG 逐頁看，agent 回報「零裁切、零空白」不可信。
- 請另一個模型看圖時，與其來回轉述意見，不如給它原始碼和明確的限制（頁數、邊距、不可刪的公式）讓它改，再自己看圖驗收。
