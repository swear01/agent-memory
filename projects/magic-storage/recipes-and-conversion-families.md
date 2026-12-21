---
title: Magic Storage 配方與轉換：未知 family、非 registry 機器與 output 解析
scope: projects/magic-storage
status: active
updated: 2026-12-22
---

配方來源、轉換機或 output 解析出問題時，依下列各段處理。

## 自動發現的配方不等於可安全執行

- 歷史方案曾把配方發現、公開 family API 與外部 processing pattern 混在一起。使用者選 A＋B，並明確排除外部加工模式。
- 以已知 family 的輸入、輸出、remainder、能源及交易契約執行，不從名稱或 ingredients 猜未知 recipe 的效果。
- 未知且缺完整 contract 的配方應拒收。通用 factory 是重用已知語意，不是任意模組的 fallback。
- 來源只完成文件方向，API、factory 與 compat workflow 尚未實作。早期的 C 方案不應再當成接受範圍。

## RecipeManager 外的轉換機（如 Nutritional Liquifier）不可默默漏掉

- 使用者指出 acceptance 中的 Nutritional Liquifier 不是 RecipeManager recipe type，而是由 TileEntity 依 food input 合成轉換資料。只列舉 recipe registry 會漏掉已承諾支援的機器。
- 先確認轉換來源是否符合既有 exact/server contract。能安全支援時以 fixture 證明；不能時保留精確的 source/API 阻擋，並在範圍文件明示不支援，不可靜默略過。
- 未驗證。

## Drying 共用 helper 把 fluid 誤升為 primary output

- 保存的 read-only audit 指出，Drying 共同 helper 遇到 ItemStackFromIngredient 時解析成空。若另有 exact fluid output，配方會被接受，fluid 被誤升為 primary。兩種 Basin family 共用此路徑。
- 在共同邊界分開三種情況：raw output absent、存在但不支援、精確非空解析成功。只有契約允許且 item 真正不存在時，才能選 fluid primary。兩個 caller 都要驗證拒收。
- 此為審查與建議，未執行 GameTest；此語意問題未驗證已修。

## resolver 快速路徑略過 null level 與空 output 的拒收

- catalog 因 adapter 不需要 available stacks，直接回傳 baseMatch，略過 built-in 與 legacy family 對 null level 或空 output 的拒收。下游雖會再次過濾，resolver 結果與記錄的 variant 數已不等價。
- 快速路徑必須滿足原 resolver 的完整前置契約，不能只憑 stack independence 推論身份已解析。
- 建議只沿用已完成的 typed plan；對應的 static test 曾失敗。沒有修後的 runtime matrix，不能因下游保護存在就稱此最佳化安全。

## 靜態 family 建立 contract 後，重建時沒有命中 cache

- single-plan typed family 直接建立 contract，沒有填入 typedContractCache，後續 Craftable rebuild 可能每次都重新建立。未驗證。
- 依靜態與動態 family 的契約，檢查 cache 的寫入、讀取與失效路徑，讓測試觀察重複 rebuild 的實際工作量。
- 同一來源中的舊測試數量、pruning fixture 與 ancestry validation 是獨立問題，另行處理。

## 極端 recipe 的 GUI 測試只用材料聚合，沒有測到位置圖

- 歷史唯讀審查指出，81 個位置被壓成最多九組材料，塞入 3×3 presentation。交易消耗量正確，但仍沒有測到真正的 9×9 版面。
- rollback fixture 可能先撞到 type cap，或在消耗後釋放 slot。
- 分開測位置圖、材料數量與輸出容量拒收。讓 fixture 在消耗後仍維持預期的容量條件。
- 來源只跑 static checks，未執行 GameTest 或 client GUI。
