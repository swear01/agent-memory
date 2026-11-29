---
title: CVSD SCE 整機 AT 與 bank 重映射入圍
scope: projects/cvsd-final-sce
status: verified
updated: 2026-11-29
---

比較 SRAM placement、bank mapping 或排程時，判準為同版 `AT = 合法完整 die × 實際 clock period × (PAT2 cycles + PAT5 cycles)`。同 clock 可用加拍換較小 die。等 AT 的面積上限是 `AT_ref / (P_new × N_new)`，固定 die 時最多可用 `floor(AT_ref / (A_new × P_new))` 拍。模型、實測和正式交件的門檻分列。

用同 SHA 的 SRAM 交易 trace 分離兩種改動。只改物理位置且保 bank、地址與時序時，原單埠拍數相同，線路、時序和新增流水另驗。若重映射使同拍的不同讀寫落在同一個 bank，按物理發出邊重算單埠、t+2、舊值世代與緩衝。固定向量的拆拍只屬該重播，不能外推整機或作任意重排下界。

先用整顆原廠宏框、同版映射的具名標準元件寬度、逐區 powered sites、PG 和功能腳 pin access 夾出合法 die 範圍。贈電的幾何工位只是上界，局部 mux／FF 面積節省不能直接折抵 die。已核 SCE259 與 N33 的公式、單埠首例及容量反查見 [MAIN 帳本的整機 AT 判準](https://github.com/swear01/cvsd-final-sce/blob/dbdcf19633f45f7b5c3c617a4d9deaa687cab7bf/exp/goal/LEDGER.md#1129-整機-at-入圍判準)。
