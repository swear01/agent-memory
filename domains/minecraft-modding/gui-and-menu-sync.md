---
title: "Minecraft 模組的 GUI 與 Menu 同步陷阱：ContainerData 16 bit、數量卡在 64、資源看不到"
scope: domains/minecraft-modding
status: active
updated: 2026-12-28
tags: [minecraft, neoforge, gui, menu, ContainerData]
---

標「未驗證」的來自程式審查或診斷。EMI 見 [EMI 整合](emi-integration.md)；終端機的設定存放與操作見 [RS2、AE2 慣例](storage-terminal-conventions-rs2-ae2.md)。

- **`ContainerData` 的大數值顯示錯誤。** 1.21.1 的容器資料封包確實用 `writeShort`／`readShort`，每個 slot 只有 16 bit。測試要讓邊界值走完整的 wire codec，直接呼叫接收函式測不出來。
- **GUI 數量卡在 64。** `SimpleContainer.setItem` 會依 `getMaxStackSize` 截斷。只修儲存端沒有用，menu 的顯示容器也要放寬上限，而且只限顯示用途；真正取物的數量與權限檢查不動。
- **啟動就崩潰，堆疊有 `setMode(monitor=0)`。** 見 [macOS 全螢幕](macos-fullscreen-resolution.md)。

## 資源種類與顯示

- **資源寫得進去，畫面卻看不到。** registry 接受 alias ID，分類程式卻只認 canonical ID，資源落入被隱藏的分頁。測試同時用兩種 ID。（未驗證）
- Mekanism 的 `isValid` 回答「型別可不可接受」，不要拿來判斷 tank 目前內容能不能再插入。（未驗證）

私人細節：用 `qmd.sh --private` 搜尋「EMI」。
