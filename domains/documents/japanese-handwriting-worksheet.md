---
title: "產生日文單字練字紙：詞表來源、去重與列印核對"
scope: domains/documents
status: verified
updated: 2026-12-28
tags: [日文, 練字紙, 片假名, 漢字, KanjiVG, 列印]
---

# 產生日文單字練字紙

## 詞表

- 公開來源：NINJAL 教育詞彙庫的 `rokusyutaisyo.csv`（cp932 編碼）、IRODORI 的 `wordlist_all.xlsx`、MARUGOTO 繁中詞表。跨來源去重，並核對中文義與拼寫。
- 同一來源的不同檔案可能不一致：IRODORI 的 Excel 寫「フランダンス」，官方 PDF 是「フラダンス」。數字數或分組前先查 PDF。
- 只看讀音欄會混入不該練的字：Tシャツ、Jポップ、JR、SOS 的全片假名讀音不是慣用字形。
- 長音與小假名各占一格，計算字數時算進去。
- KanjiVG 字形須保留 © Ulrich Apel、CC BY-SA 3.0 及來源。

## 去重

- 只合併同一課中完全相同的練寫字串；不同複合詞分開，跨課複習要不要保留先問清楚。
- 同字多詞共用一組練習格，標頭把每個假名接著自己的意思，兩組之間留較大間隔，避免讀音配錯意思。
- 合併只改練習紙的排版。原詞表和 manifest 仍保留完整單字、讀音、意思、詞性與來源頁碼，才能逐筆核對。

## 版面與列印

- 先算寬度再排版。A4 直向每行 14 格、每格 13 mm，加 18 mm 意思欄和左右各 5 mm 邊界，剛好 210 mm。
- PDF 可寫入 `DuplexFlipLongEdge` 與 `PrintScaling=None`，但仍要讀回印表機的實際設定；縮放會改變格子尺寸。

私人細節：用 `qmd.sh --private` 搜尋「日文 練字紙」。
