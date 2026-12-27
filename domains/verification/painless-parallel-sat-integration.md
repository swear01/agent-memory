---
title: 在 Painless（平行 SAT 框架）上加自己的 sharing 策略：接點、參數格式與測試陷阱
scope: domains/verification
status: active
updated: 2026-12-28
tags: [sat, painless, cadical, clause-sharing, benchmark]
---

## 接在哪裡

- 衡量新的 clause sharing 方法時，在 Painless 內繼承 `SharingStrategy`，到 `SharingStrategyFactory` 註冊新的 `-shr-strat` 編號。solver 組合與 diversification 都不動，差異才只剩 sharing。
- 自己開 32 個 CaDiCaL 副本去比 Painless 不公平：預設 `-solver=kcl` 是 Kissat＋CaDiCaL＋Lingeling，有些 UNSAT 題單獨 CaDiCaL 幾秒內解不了。
- 預設 sharing 是 HordeSat（`-shr-strat=1`）。`3` 是只看 clause 長度的 SimpleSharing；`0` 會隨機挑策略，不要拿來當對照。

## 取得 conflict 的 antecedents

- 原版 CaDiCaL 的 `Learner` 只給 learned clause 的 literals。要 antecedents 得另外掛 tracer（`add_derived_clause`）。Kissat、Lingeling 的 clause 沒有這種資料。
- **沒接上時程式照跑、不報錯**，後面用到這份資料的步驟等於沒作用。跑 benchmark 前先印實際收到的筆數。
- 載入原始 clause 時的 propagate 也會觸發 tracer，多執行緒下曾在複製 antecedents 時 segfault。載入期間停用 tracer 可通過初始化，但仍偶爾 realloc abort，heap 損壞的原因**未驗證**。

## 執行與計分

- 參數要寫 `-c=32 -t=30`。寫成 `-c 32` 會讓 `32` 被當成檔名，報 `Error parsing parameter 'c': stoi`，批次結果全部是 UNKNOWN、0.0 秒。
- CaDiCaL 用自己的 `-t` 到時會以 exit code 0 結束（SAT 是 10），runner 要記成 timeout。
- 新參數不被認得時，先刪掉舊的 `Parameters.o` 重建。
- **CNF 檔截斷時 Painless 不報錯，直接回 SAT**；CaDiCaL 會報 parse error。曾因此對 UNSAT 題回報 SAT（header 約 9,100 萬個 clause，檔案只有約 2,400 萬行）。下載腳本若看到檔案存在就跳過，殘檔會一直留著；用 `xz -t` 檢查壓縮檔，並比對 header 的 clause 數。

私人細節：用 `qmd.sh --private` 搜尋「Painless clause sharing」。
