---
title: "改 RTL 時證明內部決策不變：逐拍 monitor、延遲改動與未觸發狀態的證明"
scope: domains/verification
status: active
updated: 2026-12-28
tags: [rtl, equivalence, monitor, k-induction, yosys, pdr, sram]
---

輸出在公開測資上全對，仍可能走到不同的內部狀態。曾有一版通過全部官方測資，卻在 307 組較大語料的 7 組做出不同決策；另一版的輸出與決策 hash 全同，只有逐格比對全部中間值才發現一格算錯。

先決定要求的是「輸出相同」還是「內部也相同」。若是後者，就比全部中間值，不能用 hash 或抽樣代替。

## 逐拍 monitor

- 原始暫存器可能本來就會不同，例如改成只在讀取時抓 SRAM 後，閒置 bank 保留不同的舊值。改比**真正讀它的消費端**，並列出全部消費端。
- 不要假設消費端只在讀取後一拍取值。有讀者會在兩次讀取之間使用保留的舊值；改成「沒有讀就給 0」在幾千拍後才出錯。
- 參考模型與 RTL 的索引意義不同（實體欄位對邏輯欄位）時要先統一，否則會得到假的差異或假的一致。

## 改動會增加延遲時

逐拍比對一定失敗。改成按決策類別比「內容與順序」，再檢查新舊時間的對應單一、單調、沒有反轉，並植入一個重排確認檢查器抓得到。先用 RTL 模擬數多出的拍數：資料下一拍就要用的迴圈，加一級暫存可能多出上萬拍。

## 證明閒置或未觸發的值不影響決策

- 整個設計（約 1.1 萬個 register）直接丟 PDR，兩萬秒仍沒有結論。
- 有效的做法：property 寫成每個消費端各一條義務，SRAM 當黑盒、Q 自由，用 Yosys k-induction。每次看歸納步的反例缺哪個不變量，就補一條（reset 協定、FSM、位址對映的 shadow）。補了約 22 條後 k=3 成立。
- 這個過程找到過真的錯：遮罩用了當拍的條件，讀出資料卻屬於前一拍發出的讀取，幾百個 pattern 都沒測到。

相關：[先證明測試會失敗](prove-the-test-can-fail.md)、[RTL 抽象證書的誤判](rtl-abstraction-certificate-checks.md)、[Jasper 的 SEC 與 miter](../../tools/jaspergold/rtl-equivalence-sec-and-miter.md)

私人細節：用 `qmd.sh --private` 搜尋「rtl cut internal equivalence」。
