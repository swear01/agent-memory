---
title: AIG GPU fraig 的 CPU SAT 階段：GPU 先反駁，剩下才交給 SAT
scope: projects/aig-gpu
status: active
updated: 2026-12-16
tags: [AIG, fraig, SAT, citten, CaDiCaL, justification]
---

要替 GPU `fraig` 加「剩下的對交給 CPU SAT」前，先數 window proof 之後還開著的對數。sixteen、twenty、twentythree 有 4.5–6.8M 對，幾乎全是假候選。twenty 上有 5.1M 對是在跟常數比，多數在 level 8 以下，是 PI 組成的寬 AND，random 和 `-W 4096` 都分不開。

有效的做法（第二輪，2026-12-09）：
- **GPU justification 做到 PI，取代 SAT 反駁**：從兩根往下要求「不相等」。AND=1 時兩個 fanin 都要 1；AND=0 時選一個 fanin 為 0，優先選在第 k 組模擬 pattern 下為 0 的那個（第 k 次 attempt 用第 k 組）。依 node ID 由高往低處理，每個 thread 用 hash 加 max-heap，上限 512 個節點。只要沒有衝突，被要求的那些 PI 值本身就是反例。
  - twenty：6.16M 個開著的對，GPU 處理完只剩約 100 對進 SAT，fraig 總時間是純 GPU 的 1.7 倍。
- **每輪存的 window 反例從 2,048 組加到 16,384 組**，並以「還開著的對數」為上限。netcard 的 SAT 呼叫從 46k 降到幾百。
- **SAT 用 dataflow 排程**：一條依 (level, ID) 排序的佇列，不設 wave barrier；編碼時不等還沒做完的較低 job，因為 UNSAT 一定是證明，SAT 一定是真反例。撞到 limit、而且編碼時跳過了未完成的 job，才放到第二輪重試。
  - 用 level wave 或在編碼時等待，6s163 要 1.1 s；dataflow 只要 0.23 s。
- **每次呼叫的工作量上限要把編碼算進去**：子句 literal 數和 citten ticks 都限制在 conflicts×1000。oski 有 770k 變數的 cone，每次要 2–4 s；加上限後 oski 從 9.6 s 降到 0.46 s，AND 數不變。

仍然不行的部分：
- leon3_opt：`en ? d : q` 對 `q` 這類對，greedy justification 會衝突，結果約 22 倍於純 GPU。
- oski：大 cone 的反駁也一樣，約 11 倍。
- 試過但沒效的：
  - run-ahead gate：SAT 次數從 33k 降到 8k，但時間翻倍，因為每次 refine 循環約 1.9 ms。
  - 一層 implication lookahead。
  - 把 justification pattern 拿去模擬。
- 下一步要做的是 GPU 上能 backtrack 的反駁器，以及 1 ms 以內的 cone 限定 refine。

舊教訓：
- 每對新建一個 CaDiCaL `Solver` 太重。改用 CaDiCaL 3.1.0 內附的 `citten`，每個 thread 一個並重用；conflict limit 要自己補 patch。
- 在 CMake 啟用 C 語言時，C 編譯器會被選成 clang，要把 gcc-16 一起指定。

- justification 找到的反例目前只用來在本輪標記否證，沒有存成下一輪的 pattern。`--rounds 0` 時，每一輪都會重新否證同一批對。要讓多輪變便宜，要先把這些反例存下來。
- 結果不隨執行緒數改變，只在沒有對撞到 conflict limit 時才成立。測試要驗執行緒數不影響結果，就要同時檢查 `sat_open == 0`。

報告：`~/Documents/archive/aig-archive/aig-round4/fraig-sat/REPORT.md`。SAT 預設開啟（`-C 1000`）的版本在 PR #113（2026-12-09，head 6e564a1）。
