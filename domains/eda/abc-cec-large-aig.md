---
title: ABC CEC：假等價、逾時換引擎、拆步證明與驗收腳本的誤判
scope: domains/eda
status: active
updated: 2026-12-28
tags: [AIG, ABC, CEC, AIGER, miter, verification, script]
---

## 秒回 equivalent 時先懷疑指令

`&r IN; &r -s OUT; &cec` 不是在比 IN 和 OUT。不帶檔名的 `&cec` 拿目前網路與它的 `pSpec`（最後一次 `&r` 讀的檔）比，等於 OUT 比 OUT，永遠回 equivalent。

正確寫法：`&r IN; &cec OUT`，或 `cec -n IN OUT`（`-n` 依位置配對 PI／PO）。

## 逾時時依序試

1. **幾個引擎同時跑，採用第一個明確結論。** 平行跑 `&cec -y`、`&cec -x`、預設 `&cec`，必要時加 `cec -n`。快慢依電路而定，沒有固定贏家：
   - `-y` 在合成前後結構相近時常最快。340 萬 AND 的深圖 863 s → 6 s；180 萬 AND 的除法器由 900 s 逾時變 7 s。結構差很多的兩圖沒測過。
   - `-y` 和 `-x` 遇到不等價的電路只回 UNDECIDED，要靠預設 `&cec` 找反例。
   - `-y` 證不出來時，`-x` 或放寬時限的預設引擎可能可以，千萬節點級曾各花 24–31 分鐘。也有 `-y` 每個輸出跑滿 2 小時仍無結論的圖。
   - 按輸出切給 8–32 個執行緒沒有加速。先估記憶體：6 個大電路並行曾有 3 個被系統終止，那不是 CEC 的結論。
2. **PO 不多時，逐個 PO 做位置式 CEC。** 三張 1,600–2,300 萬 AND、50–68 個 PO 的圖，整圖逾時，178 個 PO 逐一全部證完。回報「通過數／PO 總數」，逾時的列為未知。
3. **拆步並只交出差異。** 千萬級的圖只拆步、不切差異，仍跑不完。做法：
   - 每個 pass 存一張圖，只比相鄰兩張；每步都證完，頭尾就等價。
   - 兩圖共用一套編號，先對掉相同部分：AND 樹整理成排序去重的因子集合（`balance` 到這裡就直接對上）；fanin 與真值表都相同的小 cut（最多 4 輸入）視為同一節點。
   - 剩下不同的節點連同往下 k 層切成小圖，切口當自由輸入，交給 ABC。k 由 4 開始，不過再試 6、8、10。小圖等價則原圖等價；不等價可能只是切太淺。
4. **逐替換證明。** 最佳化器若能匯出真正提交的替換，每個替換的新舊函數以同一組獨立 cut PI 做 CEC，再獨立重播這批替換重建全圖，和實際輸出比對。引用走出 cut 而沒有對應 PI 時，這筆證明失敗。

想自製 GPU 模擬加 CPU SAT 的證明器時，先查每個 SAT cone 是否都從頭重建；瓶頸在那裡時，加速模擬沒有用。

## `cec -n -p` 崩潰不代表不等價

超過約 13.4 M 個物件時，`Ivy_FraigStart` 的「節點數 × 160 bytes」以 32 位元 `int` 相乘而溢位，`malloc` 失敗後 signal 11（[abc#651](https://github.com/berkeley-abc/abc/issues/651)）。可能先跑 26–67 分鐘才崩潰，看起來像記憶體不足；加記憶體或放寬 stack 都沒用。`ifraig` 會直接撞到；讀原始碼可知，不加 `-p` 的 `cec` 與 `iprove` 也走同一函式。`&cec -y` 不經過它。

## 證明的範圍

- `sort -V` 可能把 `post_clean` 類檔名排到 `s000` 前面，使檢查點變成跨段比較。
- 檢查 cut 真值表時，把 leaf 當互相獨立會誤報：某 leaf 落在另一 leaf 的 fanin cone 時，有些組合不可能出現。改用全圖 PI 隨機模擬比對 root 與 `tt(leaf 模擬值)`，並做翻轉一個 minterm 的負對照。這是強測試，不是形式化證明。

## 包裝 cec 的腳本：怎麼判定才不會誤判通過

- **退出碼不能用。** 讀檔失敗、判定不等價、建不出 miter 時，`abc` 的退出碼都可能是 0。
- **不能在整段輸出裡搜尋成功字串。** ABC 會回顯命令和檔名：`cec -n "Networks are equivalent.aig" missing.aig` 沒有比較任何電路，輸出卻含 `Networks are equivalent`。要求某一整行以這句話開頭（後面可帶耗時），看到 `Cannot open input file` 就算失敗。
- 進度可能用 CR 分隔，先轉成換行再逐行檢查。
- AIGER 不帶 symbol 時，不加 `-n` 的 `cec` 建不出 miter。用 `cec -n`。
- ABC 不讀 ASCII `.aag`：`read_aiger` 回 `Wrong input file format`，退出碼仍是 0。用獨立的 `aigtoaig` 轉成 binary，不要用受測工具自己的匯入器，否則匯入和匯出會犯同一個錯而互相抵消。
- 0 個 PO 的網路曾讓 ABC assert 崩潰，空圖改用位元組比對。

腳本至少要有這些自測：

1. 拿掉 symbol 後仍判等價。
2. 檔名本身含 `Networks are equivalent` 且另一檔不存在，必須失敗。

## 要獨立於 ABC 的驗收

2026-12 讀原始碼的結果，沒有編譯測試。

- **換成 mockturtle 不等於擺脫 ABC。** `equivalence_checking` 用 `percy::bsat_wrapper`，`equivalence_checking_bill` 預設也是 BSAT2，公開入口沒有 solver 選項。建置時會為內附的 percy 編譯並連結 `libabcsat`。[CEC 原始碼](https://github.com/lsils/mockturtle/blob/master/include/mockturtle/algorithms/equivalence_checking.hpp) · [建置檔](https://github.com/lsils/mockturtle/blob/master/lib/CMakeLists.txt)
- **要獨立驗收時：** 輸入數少（IWLS 題目最多 16 個輸入）就用自寫模擬器窮舉。大型 AIG 另建 miter、轉 CNF，直接交給 CaDiCaL。ABC 留作對照。

私人細節：用 `qmd.sh --private` 搜尋「abc cec large aig」。
