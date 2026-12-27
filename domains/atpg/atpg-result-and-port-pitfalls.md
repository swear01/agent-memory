---
title: ATPG：cell port 不匹配的訊息排版怪異、重跑 residual 零新增偵測、計數一直長卻沒進展
scope: domains/atpg
status: active
updated: 2026-12-28
tags: [atpg, netlist, library, fault, untestable]
---

## 報 cell port 不匹配

錯誤訊息裡有奇怪的空格或排版時，容易先去修格式。先逐項核對產出的 instance、當次載入的 library、該 cell 的 port 宣告，再改轉換器。同名 cell 在不同 library 的 port 名稱可能不同：曾有 library 的 AND2 輸出宣告為 `ZN`，轉換器卻寫死 `Z`。

## 加長 time frame 或再跑一輪，新增偵測為零

- 不等於不可測，只對該設計、該設定成立。residual 總數大於 AU 數時，不能把餘數全部歸成 AU。
- 平行處理 residual 時，確認每個 worker 自己的 ATPG 物件都收到必要設定，再用相同輸入做修正前後對照。

## Exit 0 或計數成長都不算正常

- 工具反覆報內部狀態不一致，即使 exit 0 且 coverage 正常輸出，也要先保存紀錄並重現狀態更新與回溯。
- 逾時（exit 124）、迭代計數一直增加，但 gate 和 backtrack 沒變：查沒有 objective 時 caller 是否真的終止或回溯。把迴圈移到較高層不算修好。

私人細節：用 `qmd.sh --private` 搜尋「atpg result and port pitfalls」。
