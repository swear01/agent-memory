---
title: rIC3 各版本 portfolio 組態差異：1.5.2 吃 BTOR2 時沒有 bit-level kind
scope: tools/ric3
tool: rIC3
status: active
created: 2026-10-23
updated: 2026-12-22
tags: [ric3, portfolio, btor2, aiger, k-induction, hwmcc24, benchmarking]
---

# rIC3 portfolio 組態依版本與輸入格式而不同

症狀：用 rIC3 1.5.2 的 portfolio 跑 BTOR2 時常不收斂。原因是 1.5.2 吃 BTOR2 時沒有 bit-level `kind`。實測時改用 `-e kind --step 1` 即可在 5.7 到 8.1 秒內得到結果。以下為 PicoRV32 riscv-formal（ADD、SLTI、ORI）的實測，並對照 `gipsyh/rIC3` 原始碼。

## 三個版本的 CLI 與組態

- HWMCC'24 版：`gipsyh/rIC3-HWMCC24` repo 附預編 binary，`--version` 顯示 `rIC3 1.0.0 commit_hash:28497e91`。rIC3 repo 的 tag `HWMCC24` 指向 `9b604267`。舊 CLI 為 `rIC3 [-v N] [-e ENGINE] <model>`。預設 portfolio 有 16 個 worker：11 個 IC3、4 個 BMC、`kind --step 1`。AIGER 與 `.btor/.btor2` 用同一組 worker（BTOR2 先經 `btor_to_aiger`）。成功時 exit 20，並印出 `result: true`。
- 1.5.2（crates.io 與 GitHub 最新 release）：`src/portfolio/portfolio.toml` 依副檔名選組態。`.aig/.aag` 用 `bl_default`，裡面有 `-e kind --step 1`。`.btor/.btor2` 用 `wl_default`，沒有 bit-level `kind`，改成 `wl-kind --step 1` 與 `wl-bmc`。
- master `8c6df1b`（版本字串 `v1.5.2-106-g8c6df1b`，Cargo 版本仍是 1.5.2，沒有新 release）：CLI 為 `ric3 check [--ui false] <model> portfolio`。不論輸入格式一律用 `bl_default`，其中包含 `kind --step 1 --simple-path`。
- master 只印 `UNSAT`，exit code 一律為 0。必須讀輸出判斷 verdict。
- master 可用穩定版 rustc 1.93 執行 `cargo build --release --locked` 建置，並設定獨立的 `CARGO_HOME` 與 `CARGO_TARGET_DIR`。

## 1.5.2 吃 BTOR2 的效果

riscv-formal 只在 cycle 20 檢查一次，bit-level k-induction 在 depth 21 即可完成證明。同一個 `write_btor -s` 產生的 BTOR2：

| rIC3 | 參數 | ADD | SLTI | ORI |
| --- | --- | --- | --- | --- |
| HWMCC24 | portfolio | 26.3 s | 11.2 s | 18.9 s |
| 1.5.2 | portfolio | TIMEOUT（1800 s，先前 69 分鐘也沒有結果） | TIMEOUT | 581 s（IC3 勝出） |
| 1.5.2 | `-e kind --step 1` | 8.1 s | 5.7 s | 6.4 s |
| 1.5.2 | `-e wl-kind --step 1` | 停在 depth 20 之後，1800 s TIMEOUT | — | — |
| master | `check portfolio` | 69.8 s | 163 s | 64 s |

- 1.5.2 改吃 AIGER 時，`bl_default` 中的 kind 會勝出，ADD 約 40 s。
- 要比較時間時，改用 AIGER 或 master，或直接指定 `-e kind`。

## master 比 HWMCC24 慢的原因

- 三個版本最後都是 kind 勝出，差別在 portfolio 裡的 kind 參數。
- master 的 `bl_default` kind 從 commit `92f17e4` 起多了 `--simple-path`。這讓此題單跑的 kind 慢約 4.7 倍。
- 在 16 個 worker 的 portfolio 裡，kind 還會再慢 2 到 4 倍。推測是與其他 worker 搶核心和記憶體頻寬，沒有另外量測。
- 要複現 HWMCC24 的速度，用 `ric3 check <model> portfolio --config bl_hwmcc`。同一份 `portfolio.toml` 的 `[bl_hwmcc]` 仍是 `kind --step 1`。ADD B0 上，`bl_hwmcc` 的時間為 30.45、30.31、17.52 s，預設 `bl_default` 為 69.77、68.62、100.10 s。

## 只給 1 顆核心時 portfolio 比單跑 ic3 慢很多

- portfolio 的十幾個 worker 共用同一顆核心，每個引擎只拿到幾分之一的 CPU。
- 例：agentic-ic3-repro 的 baseline 用 `taskset` 綁 1 顆 E-core、3600 s，rIC3 為 master 4d63899。SecIC3 cache_miter 的 portfolio 逾時，`ic3` 單跑 SAFE 2095 s。LLM-Miners fifo_vis 的 portfolio 為 SAFE 2246 s，`ic3` 單跑為 SAFE 284 s。
- 論文若在多核機器上跑 portfolio，單核 portfolio 的數字不能直接拿來比。要嘛也報單引擎（`ic3`），要嘛註明核心數。

## 其他陷阱

- HWMCC24 版只檢查第一個 bad（`src/transys/mod.rs` 取 `aig.bads[0]`）。用多 property 的 AIGER 跑時，結果只代表第一個 assert。1.5.2 與 master 會 OR 全部 bad（`compress_bads`）。
- HWMCC24 版和 1.5.2 的 portfolio temp dir 都寫死在 `/tmp/rIC3/`。worker 與父行程在同一個 process group，可用 `killpg` 收掉。時限問題見 [portfolio 時限](portfolio-time-limit-not-enforced.md)。
- 相關實驗：[NeuroAbs decision 實驗](../../projects/rtl-relate/neuroabs-decision-experiment-2026-10-22.md)。
