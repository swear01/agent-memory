---
title: IC3 證不出來時：抽象（放開暫存器）為什麼常常沒有變快
scope: domains/verification
status: active
updated: 2026-12-28
tags: [formal, ic3, case-split, abstraction, cegar]
---

- 把暫存器放成自由值，即使 state 真的減少，證明時間也可能幾乎不變。被拿掉的邏輯若本來就和證明無關，IC3 自己會忽略。
- 只在 assertion 加條件（`~c | p`）不會縮小 cone of influence。要把 case 條件代入電路再化簡。
- 抽象有用的情形：COI 內有大量邏輯，但這個性質不需要。例如 CPU 指令性質拆成單一 case 之後，其他 case 的資料路徑。
- 「拆 case＋抽象」變快時，另跑「只拆、不抽象」，否則拆分的功勞會被算到抽象頭上。
- 替每個自由值記住來源訊號，出現假反例時才知道該還原哪一個。反例的 replay 見 [抽象證書檢查](rtl-abstraction-certificate-checks.md)。

用 Yosys 做抽象見 [abstract 與真的切斷](../../tools/yosys/abstract-enable-and-real-cut.md)。

私人細節：用 `qmd.sh --private` 搜尋「case split 抽象 IC3」。
