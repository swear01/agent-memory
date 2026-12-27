---
title: "Design Compiler 一堆路徑差一樣多：path group 分組的實測效果、加權代價與面積實驗"
scope: domains/eda
status: active
updated: 2026-12-28
tags: [design-compiler, group_path, critical_range, OPT-1215, synthesis, timing, area]
---

合成報告裡有一批路徑只差一點就過，卻全用最小的元件；或違規有幾千條、每個暫存器家族的 WNS 都差不多。先查它們和誰同一個 path group。

- DC 集中修每個 group 裡最差的路徑；同組有一條修不掉時，其他較輕的違反輪不到，或為了省面積被放鬆到 WNS 附近（由下面的對照推得）。

## 做法

- 用 `group_path` 把修不掉的路徑單獨分一組，再讓真正要修的路徑自成一組。同一份 RTL 只改分組：不過的端點 77 → 0，最差迴路 −0.359 → −0.133 ns，面積幾乎沒變。改 RTL 加管線多花 384 拍，仍剩 32 個端點。**先試分組，再考慮改 RTL。**
- 比較多個區塊時，一個區塊一個 group。只有預設一組時，單獨合成會過的兩個區塊在全晶片裡變成 −0.47／−0.58，兩個版本的排名還反過來。
- 每個暫存器家族各開一組也有用，全部拿掉 WNS 退 0.03 ns，面積只省 0.15%。
- 週期縮多少、slack 就剛好少多少，表示有一條固定延遲的路徑（實例是晚到的 reset input port 加大 buffer），DC 只顧那一條。先處理它，並為每個暫存器家族各開一個 `group_path`。
- 只差 0.01–0.03 ns 時，對該 group 加 `-critical_range 0.05` 曾收回時序；之後仍要重跑 gate sim。

## 加權重要付代價

- 對三群失敗路徑加權 5：面積 +31k µm²，還產生一個組合自迴圈，post-route 比未加權更差。
- 另一案加權後時序會過，但每次都多 17–38k µm²（總面積約 630k）。

## 控制訊號扇出

- 多加一層「預先算好」的暫存器可能只把瓶頸往前移一拍。實例最後是把整段控制改成提前一拍由暫存器產生才收斂。
- reset 副本漏列 `sync_set_reset` 會讓 gate sim 卡死，全列又傷時序與面積，見 [gate level sdf sim debug reset x](gate-level-sdf-sim-debug-reset-x.md)。

## 面積實驗

- 時序已貼邊時，省 flop 但加深邏輯的改法多半變大：DC 放大 cell 追時序，組合邏輯增加的面積曾是省下 flop 的兩倍。
- 模型或人工估的面積只能用來排序，實例差到約 3 倍。先把新增的核心單獨合成量過，再決定要不要寫整份 RTL。
- 「netlist 本來就是平的，ungroup 沒用」是錯的：拿掉 `-no_autoungroup` 仍有小幅改善。流程選項直接跑一次比推論快。

分組後 WNS 要取所有 group 的最小值，見 [假的 0 violation](design-compiler-false-clean-and-closure-lottery.md)。以上多為合成後的數字，佈局後是否維持未驗證。
相關：[逼近最小週期](dc-period-sweep-nonmonotonic.md)、[合成選項](design-compiler-retime-area-tuning.md)
私人細節：用 `qmd.sh --private` 搜尋「dc path group starved by unfixable path」。
