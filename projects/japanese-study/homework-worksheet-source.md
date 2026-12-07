---
title: 日文二上各課作業（宿題）題目與解答的位置
scope: projects/japanese-study
status: verified
updated: 2026-12-07
tags: [日文, 作業, 宿題, NTU COOL, 練習題]
---

使用者說「日文 L〇〇 作業／幫我填答案」時，題目不在 `學習紀錄/碩一/日文二上`（那裡放成品與掃描），而在 Google Drive 的 `document/學校講義/碩一/日文二上/`，先看那裡，不必上 COOL。COOL 的作業區沒有設作業項目。

找檔教訓：Spotlight（mdfind）搜不到 Google Drive 同步資料夾裡的檔案，要用 `find` 掃整個雲端硬碟，或用 Drive connector 以「練習題」搜標題；只搜「L17／17課」會漏掉，因為檔名是 L13-L18。

- 題目：`學校講義/碩一/日文二上/練習題L13-L18.pdf`（另有 `練習題L19-L24.pdf`），與 COOL 上同名檔相同。來源是 NTU COOL 課程「日文二上 Japanese (Ⅱ)」（course id 64097）的文件「練習題L13-L18.pdf」，是東京外大『大学の日本語』文法宿題，每課 4 頁左右。頁碼：L13=1、L14=5、L15=9、L16=13、L17=19、L18=23。
- 老師的解答：同課程文件「大學的日本語練習題解答L13-18.pdf」，最後一大題通常是自由回答，沒有標準答案。
- 雲端沒有、才需要從 COOL 取得時：內建瀏覽器通常已登入 COOL。瀏覽器直接開下載連結會失敗，改用頁面內 `fetch('/api/v1/files/<file_id>/public_url')` 取得帶 verifier 的連結，再用 curl 下載。
- PDF 文字層是亂碼（只有 `Lesson17` 這種英數可搜），讀題要用 `pdftoppm` 轉圖。
- 填答案：`uv run --with pymupdf` 用 TextWriter 把答案疊到空格上，字型用系統的 Klee.ttc；輸出放在日文二上資料夾，檔名比照 `L17作業_<姓名>_已填答案.pdf`。

驗證：2026-12-07 依此流程完成 L17，四頁答案皆對準空格，並與老師解答一致。講解時漢字附假名，見 [[kana-readings-in-tutoring]]。
