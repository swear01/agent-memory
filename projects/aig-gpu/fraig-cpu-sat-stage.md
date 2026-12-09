---
title: AIG GPU fraig 的 CPU SAT 階段在 EPFL MtM 大圖不可行
scope: projects/aig-gpu
status: active
updated: 2026-12-09
tags: [AIG, fraig, SAT, citten, CaDiCaL]
---

要替 GPU `fraig` 加「剩下的對交給 CPU SAT」前，先數 window proof 之後還開著的對數：sixteen、twenty、twentythree 有 4.5–6.8M 對，不是幾百對。`-W 4096`（262k 組 pattern）後 twenty 仍有 5.0M。這些幾乎全是假候選：twenty 上 3.3M 次 SAT 全部 SAT、0 個新證明，每個反例只分開約一個其他候選。每波之後對 15M 節點整圖重模擬佔 62 s（GPU 部分 0.76 s）。oski15a08b00s-comb 的 cone 深約 550 層，8.4k 次呼叫要 10 s。中型圖則有效，能接近 ABC `&fraig -x` 品質：6s163 690,846 → 678,565（ABC 677,853）。

做法上的教訓：
- 編碼時把已證明的節點代換成代表點，再按 (level, ID) 分波求解。6s163 的 UNSAT 從 5.2k 升到 12.9k，時間從 6.2 s 降到 0.6 s。
- 每對新建一個 CaDiCaL `Solver` 太重（b19 每次約 350 µs，大半花在建構和加子句；3.1.0 又比 2.1.3 慢）。改用 CaDiCaL 3.1.0 內附的 `citten`（每個 thread 一個，`citten_clear` 重用），快 3–4 倍。它只有 ticks limit，conflict limit 要自己補 patch。
- 在 CMake 啟用 C 語言時，C 編譯器會被選成 clang，導致 libstdc++ 連結失敗。要把 gcc-16 一起指定。

在大圖找到 GPU 端的大量反駁方法（把 justification 一路做到 PI）之前，不要把這個 SAT 階段設成預設開啟。報告與數據：`~/aig-round4/fraig-sat/REPORT.md`；WIP 分支 `feat/fraig-sat` commit 5e5644a（未 push）。
