---
title: "新增 drag-drop 路徑要沿用排程附件限制"
scope: tools/hapi
status: active
updated: 2026-12-22
---

# 新增 drag-drop 路徑要沿用排程附件限制

症狀：drag-drop 只檢查 inactive／sending，沒有檢查附件按鈕與貼上已有的 `pendingSchedule` guard，因此可能送出 backend schema 禁止的排程加附件組合。

- 在共同的附件入口保留同一份限制。附件 disabled 時，drop overlay 與游標提示也要一致顯示 disabled。
- 只有在 dragover 與 drop 辨識出 `Files` payload 後，才呼叫 preventDefault。附件 disabled 時仍要阻止瀏覽器開啟檔案，但不加入附件。
- 非檔案拖放保留原生行為，例如把選取的文字拖進 composer。
- 不採用「合成 DragEvent 絕不會帶 File」這個說法。

未驗證：排程拒收，以及真正從右側拖入檔案上傳的端到端結果。畫面測試不能代替整條附件路徑。另外兩個拖放問題已處理；locale 問題仍在，瀏覽器驗收尚未重跑。
