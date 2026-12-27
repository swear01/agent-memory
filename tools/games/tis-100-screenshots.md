---
title: "用 computer-use 在 macOS 截 TIS-100 畫面"
scope: tools/games
status: active
updated: 2026-12-28
tags: [tis-100, computer-use, steam, screenshot, macos]
---

- **安裝。** `open steam://install/370360` 只會跳出要點確認的對話框。macOS 上 Steam 視窗屬於 helper process，computer-use 點不到，要請使用者按 Install。遊戲視窗是另一個 process（`unity.Zachtronics.TIS-100`），可以操作。
- **點擊被拒，說會落在 `Steam Helper`。** Steam 視窗蓋在上面，先讓遊戲回到最前面。
- **輸入多行程式。** 用 computer-use 打字，換行會消失。把程式寫進新的存檔 slot（`<關卡編號>.<slot>.txt`，例如 `10981.1.txt`），再到遊戲裡打開。不要動使用者原有的 slot。
- 存檔的節點編號 `@N` 會跳過壞掉的節點，不是照格子位置數。
- 跑完一關會更新使用者的最佳紀錄，要先說明。只需要困難關卡的畫面時，直接開使用者原有的程式按 RUN 或 FAST。
- 沒做完的程式會有錯誤橫幅或卡死，截圖要標明不是解答。
