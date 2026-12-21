---
title: "Layout 改成 machines 陣列時要同步所有 consumer，並讓多列 layout 完整呈現"
scope: projects/hexapharma
status: active
updated: 2026-12-22
---

# Layout 改成 machines 陣列時要同步所有 consumer

原始 TypeScript errors 顯示 renderer 與 UI 仍把 machine 當 tile、建立缺 machines 的 layout，且 analyzeThroughput 仍傳舊參數；bottleneck 已是實例數字 ID，renderer 卻當 type ID。

沿模型建立、分析、渲染與互動的所有 caller 完成契約變更，區分實例身份與種類，不以 cast 或補舊欄位掩蓋分歧。目前只完成盤點與準備修改，尚未通過 typecheck 或遊戲驗收，不能把理解新模型稱為遷移完成。

## 多列 layout 不可在 UI adapter 截成第一列

compileTemplate 已輸出多列、含 L 形或二乘二機器的 layout，但 Factory recipeLayout 仍只複製 row zero，既有 adapter 會截斷。

- 讓 UI 使用完整 width、height、tiles 與 machines，並以非首列有有效機器的案例驗證顯示和執行。
- Compiler 正確不代表 consumer 沒有丟資料。
- 新地圖數量需直接驗 map count；seed 改變只證明重新生成，不能代替三張地圖的斷言。
- 修後的完整遊戲結果尚未驗證。
