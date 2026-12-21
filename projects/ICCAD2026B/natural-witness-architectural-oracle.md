---
title: "Natural witness 必須由合法程式與獨立架構 oracle 區分變體"
scope: projects/ICCAD2026B
status: active
updated: 2026-12-22
---

# Natural witness 必須由合法程式與獨立架構 oracle 區分變體

兩個典型症狀，都不能直接當成自然 witness：

- 非法 opcode 在 fixed 與 mutant 都抑制架構副作用，兩者只差在 force 才能觀察到的內部狀態。
- 自然 JALR 候選因為 buggy 版也會通過，而被拒絕。

若 natural body 契約禁止 force／release，就不能拿內部 witness 充作新的自然 family。先確認合法輸入下可觀察的架構差異，以及獨立 oracle。不要外推為所有程式都永遠無法區分。
