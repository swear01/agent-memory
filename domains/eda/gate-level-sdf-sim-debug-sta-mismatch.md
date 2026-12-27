---
title: "STA 乾淨但 SDF 模擬失敗或算錯：四捨五入、X 走慢邊、clock gate 少一拍、recovery"
scope: domains/eda
status: verified
updated: 2026-12-28
tags: [sta, sdf, vcs, setup, recovery, slack, x-propagation, clock-gating, useful-skew, input-delay]
---

# STA 乾淨但 SDF 模擬失敗，與模擬 0 violation 但沒驗到

clock gate 與 latch 造成的不一致見 [gate level sdf sim debug clock gate latch](gate-level-sdf-sim-debug-clock-gate-latch.md)。

## Slack 0.00，模擬差幾 ps

- 報告的 0.00 是四捨五入，SDF 各段延遲又各自取整；曾在長測資接近結尾才出現一筆 −2 ps。留正的餘裕，選週期以 gate sim 的違規數為準。
- 不要改寫 SDF、放寬檢查或改精度讓它通過。看違規那一拍哪個控制訊號在切換；改 RTL 讓那條路徑在該拍不翻轉，曾根治。

## 晚到的 X 走每一級較慢的邊，造成假的 setup violation

- 1→X 被當成下降，用較嚴的下降 setup 檢查，實際到達卻走上升路徑，所以 PrimeTime 用同一份 SDF 重算也沒有負值。輸出通常全對。
- X 可能在 reset 之後上萬拍才出現。首選在 RTL 擋掉來源（reset 期間同步清零、讀取前有值），佈局就不必替那些 pin 留餘量。
- 不能改 RTL 時，用精確週期的 SDF 模擬量每個可疑 D「最後一次變化到 clock edge」減去 setup 限值，訂正的下限，post-route 對那幾支 pin 多留 setup。monitor 要涵蓋上電就是 X 的 pin 的第一次變化。
- 調整 STA 最差的幾條沒有用，兩邊的排名對不起來。
- 症狀：某個 flop 的 setup 在 STA 是 +71 ps，模擬卻差 8 ps。
- 原因：四態模擬中，net 由 1 變 X 用 fall delay，由 0 變 X 用 rise delay。X 每過一級都可能走較慢的 arc。STA 只算邊緣方向前後一致的路徑。實測一條 15 級路徑有 9 級走了相反且較慢的 arc，比 STA 晚 48 ps，每級延遲都和 SDF 相符。
- 查法：對出事的 endpoint 逐級比對波形與 SDF 的 rise／fall，確認是這個原因再決定修哪一級。
- 「每級取 rise／fall 較慢值」的保守估算只能用來找位置，不能當門檻。一份全套模擬乾淨的版本有 121 個負 endpoint，最差 −76 ps；別的版本的 −51、−62、−82 ps 卻是真違規，估為 +4 ps 的點也實際差 7 ps。以精確週期的模擬判定。
- 有效的修法：
  - 對調 OAI22 的兩組輸入，面積不變，估算由 −12 變 +37 ps。
  - 把慢 arc 上最小驅動的一兩顆 gate 放大一級。
- 無效的修法：放大 capture flop（−32 變 −62 ps）；縮小它的 clock leaf，會一起拖動同一葉的其他 sink。
- X 若來自沒寫過的 SRAM 位址，從讀取端擋：不需要的讀取就關掉讀致能，或保留上一個有效位址。實測讀到 X 的次數由 11,000 降為 0，週期數不變。這樣不碰 SRAM 輸出後的關鍵路徑，比在輸出後加遮罩或逐條 ECO 好。

## Clock gate 的 enable 晚到，模擬不報違規

- 症狀：0 個 timing violation，卻有一筆輸出錯。同一份檔案把週期放寬 50 ps 就正確。
- 原因：enable 只差 4 ps，clock gate 在第 32,341 拍少送一個 pulse，下一拍的 SRAM 位址就錯了。
- 查法：和已知正常的 netlist 逐拍比 gated clock 的 pulse，找第一個缺少的 edge。
- 規則：STA 對 clock gate enable 的負 slack，不能以「模擬沒有 violation」放行。

## 零餘裕與重接時脈

- STA 收到剛好 0 ps 不算過。靠重接幾顆 flop 的時脈把 −8 收到 0 的版本，兩次都在精確週期模擬失敗，STA 恰為 0 的 endpoint 也違規。
- 把一顆餵 SRAM D 的 flop 時脈延後 53 ps 後，112 組有 3～4 組失敗，0 violation，STA 還有數百 ps 餘裕。輸出正確的組裡也有總拍數改變的。成因沒查出。重接時脈時避開餵 SRAM 的 flop。
- 重接時脈後要跑全套，並要求每組總拍數和標準答案完全相同。只比輸出或只數 violation 會漏。

## 輸入 flop 的時脈比 testbench 送資料還晚

CTS 開 useful skew 後 STA 正常，post-sim 卻上萬筆違規且幾乎都在輸入 flop：時脈樹延遲超過 testbench 的輸入延遲，新資料早一拍打入。ideal latency 加上負的 source latency 會讓 STA 看不到。CTS 後就量 clock port 到輸入 flop CK 的 propagated delay，要小於輸入延遲並留 hold 餘裕；後續 sizing ECO 救不了，超標就停掉。

## 非同步 set/reset

- 為了消 X 或縮短 setup 換成帶 async reset 的 flop，會多出 recovery／removal 檢查。廠商 model 可能有寫死、SDF 蓋不掉的限制，合法窗口等於週期減去兩個限制之和，短週期時可能沒有窗口。setup／hold summary 看不到這種違規。
- 放寬週期的模擬全過不能證明 reset 時序，要先在實際週期驗過再投入佈局。
- 在 APR 調 reset 樹對準窗口，連續三次失敗：各 flop 的時脈到達時間不同，一條 reset 線無法一起對準。改成同步 reset 或在 D 端 AND，再從 netlist 確認沒有由暫存器驅動的 async 腳。
- Innovus 可能把 async reset flop 的檢查寫成 `RECREM`，而 cell model 只認 `SETUPHOLD`；對不上時用 model 內建的預設上限而報違規。改同步 reset 後，原生 SDF 可直接用。

## 0 violation 可能是沒有打到

- FF 的 clock 是 X 時 timing check 不會觸發，判定規則見 [sdf sim zero violations coverage](sdf-sim-zero-violations-coverage.md)。FF 清單從 netlist 取，合成可能複製、合併或 retime，不能用鄰近的 FF 代替。
- SRAM 的 CLK→Q 比週期長時，資料被默默吞掉，見 [sram clk to q exceeds period](sram-clk-to-q-exceeds-period.md)。
- 第一個失敗點停住後，後面的違規被藏起來；做 ECO 對照時要比對每一個 checker word。
- 規格檢查清單逐一寫出每個輸出在 reset 中、放開後第一拍的預期值。多輪「0 FAIL」曾漏掉 ready 在 reset 期間是 X。

相關：[gate level sdf sim debug](gate-level-sdf-sim-debug.md)、[design compiler false clean and closure lottery](design-compiler-false-clean-and-closure-lottery.md)

私人細節：用 `qmd.sh --private` 搜尋「gate level sdf sim debug sta mismatch」。
