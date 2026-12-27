---
title: 可現場操作的 HTML 簡報（Artifact＋three.js）：影片、離線備份與錯視示範的坑
scope: tools/documents
status: active
updated: 2026-12-28
tags: [artifact, html, three.js, presentation, demo]
---

2026-11 的經驗：Slides 類型的 artifact 不能在投影片內拖拉元件，也不能嵌 YouTube。要現場示範，改發布自訂 HTML 頁。

- **影片：** 自訂頁同樣不能嵌 YouTube。把影片剪短，連同截圖當檔案跟頁面一起發布，就能在頁內播放。
- **離線備份：** 內嵌所有資源的單一 HTML 放在雲端硬碟時，要下載後用瀏覽器開，線上預覽不會執行。
- **自動檢查時換頁沒生效：** 若頁面只在載入時讀 `location.hash`，改 hash 不會換頁，測到的一直是同一頁。用「下一頁」按鈕逐頁檢查。

## 3D 錯視示範

- **兩段路對齊了，看起來仍是斷的。** 較靠近鏡頭那段的端面和描邊會畫在另一段前面。對齊時隱藏接縫處的端面與邊線，兩段用同色，並放大截圖確認。
- **手動很難對準。** 拖曳中不吸附；放開時若離對準角度不到約 15°，用短動畫吸附過去。
- **比較「畫面座標有沒有變」時誤報。** 版面還沒穩定就取初值，或把 −0.00 和 +0.00 當成不同。每次操作前後各取一次再比。

Slides 類型的做法見 [Slides artifact](slides-artifact-workflow.md)。
