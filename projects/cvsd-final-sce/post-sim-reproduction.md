---
title: CVSD SCE 交件後重匯 SDF 與重現實際時脈
scope: projects/cvsd-final-sce
status: verified
updated: 2026-12-02
---

有些 SCE 候選的 APR 報告與 post-sim 各採不同週期。驗證封包時，從乾淨解壓的 `final` 還原資料庫，記錄 `i_clk` 週期與 `getDelayCalMode -SIAware -quiet`，再直接 `write_sdf`。排除 DATE 後比較交件 SDF 的內容，並把重匯的檔案實際代入 post-sim。SI-aware delay 會隨週期改變。v2 在 2.95 ns 重匯時有 9,375 個 delay entries 改變，PAT0 開始出現 timing violations。只恢復 1.81 ns 再匯出，即與交件版本相同。SCE343 的匯出流程已把 `SDFSI=0` 設為預設，使 finish、匯出及存檔使用一致模式。每個新封包仍可用上述重匯比較確認。[v2 稽核紀錄](https://github.com/swear01/cvsd-final-sce/blob/5214ffa9fe5e151ae84608d9b0093d7ebbd155c1/exp/goal/LEDGER.md) · [SCE343 匯出設定](https://github.com/swear01/cvsd-final-sce/commit/33d3353604c204083c126a1045e68590e3e275ed)

評估接近 SRAM pulse 下限的申報週期時，保留官方 TB 的完整回歸，再用同一 netlist、SDF 和 cell models 另跑只將 TB precision 改成 1 ps 的診斷。官方 TB 用 10 ps precision 對 `#(PERIOD / 2.0)` 每半拍取整。宣告 1.79 ns 時，VCS 的實際時脈是 1.80 ns。用被動 monitor 量根時脈和每個 SRAM CK 的 high/low，報告明列宣告與實測週期。v2 的 trunk＋ready ECO 在這兩個 TB 跑 PAT2 都得到 42,884 cycles 和零 timing violations，但 28 個 SRAM 的最短 low 分別為 914 ps 和 909 ps。相同功能結果可能掩蓋這 5 ps 脈寬差。實測存於 valkyrie 的 `/var/tmp/xm-duty-gpt/release/{decl179,exact179}/pat2/result.json`。
