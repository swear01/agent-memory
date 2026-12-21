---
title: GUPS EDA Final Project 教材包與工具陷阱
scope: projects/ntu-gups
project: ntu-gups
status: active
updated: 2026-12-22
---

# GUPS EDA Final Project 教材包

## 正本在哪
- 正本是整包資料夾：swop（Windows）`<swop-home>/Documents/gups_final/innovus_u18_tutorial/`。Downloads 裡的 html 只是使用者方便看的副本，不是正本；改版要回寫整包，回寫後用 MD5 逐檔比對。
- 工作站正本對應 `/cad/tutorial/innovus_u18_tutorial/`。打包 `git archive HEAD` 時排除 `ta_notes/`、保留 `run/`，root:PDK_approved、目錄 750、文件 640。跨 Linux/macOS 比對 MD5 前兩端都 `LC_ALL=C sort`，再用 gupstest 核 `cp -r`。Drive 的 GUPS助教 教材包與 `innovus_u18_answer_key/ta_notes/` 分開。
- COOL 上傳採 Canvas files API：頁面取 upload slot → shell `curl -F` → 頁面 `create_success`。內建瀏覽器 fetch localhost 曾失敗。作業說明僅放解壓開 `index.html`、zip 交件法及附檔連結，保留 Due 欄位為截止時間來源。正式配分查 COOL 和教材包。

- `index.html` 是唯一教學頁（英文 EMI，0 CJK）：評分→00 Setup（環境、X11、MobaXterm 連線）→Part A CLI（01 模擬、02 合成、03–10）→Part B GUI（B01–B08）→Exploration→Submit。不要再拆 `gui/`、`homework_gui.html`、`windows_gui.html`；不要「Shared steps」分組（01/02 是有評分練習的 CLI 步驟）。
- 所有表格與問答在 `homework/answers.html`（沿用原本的答案卷做法：Name/ID、Save answers 用 File System Access API 存回同檔、Files 區直接顯示同資料夾的截圖並標 Found/Missing，`.tcl/.txt` 用 `<script>` 探測）。教學頁只留 Hand in 勾選與 `answers.html: …` 指引，不放輸入框、不放上傳預覽。使用者曾明確要求「照原本的做法」，不要把答案併進教學頁。
- 答案卷數字題拆成獨立小格並用 `pattern` 做格式檢查（整數、小數、8 bits、hex byte、cell 名、LSB/MSB），只有簡答與申論題用大 textarea；使用者明確要求這樣比較好批改。
- 教學頁 Submit 用 `<pre class="tree">` 畫出繳交資料夾樹（`homework/` 以下每個檔案加說明，`.tree-note` 不能用 `.note`，會撞到既有提示框樣式）。新增繳交檔要同步改答案卷 Files 區、Submit 樹、Hand in 張數。
- Exploration 截圖不檢查 Found/Missing（每人做的不同），X6 可交任意多個自選設定。
- 圖在 `images/*.webp`；TA 專用 `ta_notes/`（`answer_key.md` 為實跑參考答案）。
- X5 要從 `gui_06_place` 先設 `design_top_routing_layer 3` 再做 CTS/route。不要從 `gui_07_cts` 設 3（會 `NRDB-954`），設 2 會 SEGV。
- Innovus、Genus、Verisium 的 GUI 與指令陷阱見 [final-project-eda-tool-notes.md](final-project-eda-tool-notes.md)。
