---
title: GPU 邏輯合成：文獻、程式是否公開、加速倍率的基準與工具實測
scope: domains/eda
status: active
updated: 2026-12-28
tags: [GPU, AIG, CULS, NovelRewrite, resubstitution, transduction, CEC, fastLEC, ParaFROST]
---

經查作者論文頁、論文原文、CULS README、CUHK 研究紀錄與 ASP-DAC 2027 官方議程，GPU AIG 最佳化可按算子分成 rewriting → refactoring／balancing → resubstitution → don’t-care resubstitution。

## 核心文獻與程式狀態

- Shiju Lin et al., “NovelRewrite: Node-Level Parallel AIG Rewriting,” DAC 2022. 以 logical cuts 做節點層級 GPU rewriting。CULS 公開程式：<https://github.com/cuhk-eda/CULS>；作者／CUHK 紀錄：<https://research.cuhk.edu.hk/en/publications/novelrewrite-node-level-parallel-aig-rewriting-2/>。
- Tianji Liu and Evangeline F. Y. Young, “Rethinking AIG Resynthesis in Parallel,” DAC 2023. GPU refactoring 與 AND balancing 使用可平行替換且避免 data race 的框架，和 rewriting 組成 GPU `resyn2`。論文：<https://tefantasy.github.io/docs/dac23_gpu_logic_resyn.pdf>；CULS 提供基本實作。
- Lin Li, Rui Li, and Yajun Ha, “A Recursion and Lock Free GPU-Based Logic Rewriting Framework Exploiting Both Intranode and Internode Parallelism,” IEEE TCAD 2023, DOI 10.1109/TCAD.2023.3251741. 重點是同時挖掘單節點子程序及跨節點平行度、降低遞迴與鎖的限制。公開程式狀態尚未確認。
- Yang Sun et al., “Massively Parallel AIG Resubstitution,” DAC 2024. 平行 divisor 收集、候選評估、網路更新，並設計無循環相依的候選收集和衝突處理。論文：<https://tefantasy.github.io/docs/dac24_gpu_resub.pdf>；CULS 有基本 resubstitution 程式。
- Tianji Liu et al., “A Unified Parallel Framework for LUT Mapping and Logic Optimization,” 線上發表於 2024、正式刊於 TCAD 2025, 44(1):214–226, DOI 10.1109/TCAD.2024.3429079. 框架除 LUT mapping 外，也用預先計算資料庫做 GPU AIG optimization。mapping-based AIG optimization 未公開原始碼。
- Yang Sun et al., “Scalable Parallel Logic Resubstitution with Advanced Don’t Care Optimization,” IEEE TCAD Early Access 2026, DOI 10.1109/TCAD.2026.3671670. GPU window-based k-resubstitution 加入 SDC／ODC、平行 divisor 收集／候選評估／更新，並平行計算 ODC 與漸進擴張 window。CULS README 將含 don’t-care 的進階版本列為未開源、可申請執行檔；勿和 DAC 2024 公開的基本 resubstitution 混為一談。
- Zhuofan Lin and Shiju Lin, “GPU-Accelerated Efficient Transduction for Logic Optimization,” DATE 2026. GPU 加速 transduction 所需的布林模擬與 compatible ODC。公開程式：<https://github.com/Lin-HKUST-Guangzhou/gpu-transduction>。論文測試基準約 16–18 個 primary inputs，故與一般大圖上的局部 rewriting／resubstitution 不應視為同一擴展範圍。

CULS README（檢視日期 2026-10-21）公開 rewriting、refactoring、balancing、基本 resubstitution、`resyn2` 和 `resyn2rs`；mapping-based AIG optimization 與進階 don’t-care resubstitution 則提供二進位檔申請方式，沒有公開原始碼。硬體依賴列為 CUDA 11.4–12.5；實際建置前需重新核對環境相容性。

## 後續觀察

ASP-DAC 2027 官方議程已列出但會議尚未舉行：Zewen Li et al., “GARDEN: GPU-Accelerated Rapid Divisor Extraction” 平行化全網路 divisor 生成／抽取；Ziang Ge et al., “Fast Delay-oriented Logic Optimization with Parallel SOP Generation” 平行化 minterm 層級 SOP 生成。這兩項適合作為後續文獻觀察，不應寫成已完成發表或已可取得原始碼。議程：<https://easychair.org/smart-program/ASP-DAC2027/2027-01-28.html>。

## 讀加速倍率前先看比較對象（2026-10 查核）

論文的倍率使用不同 GPU、基準、CPU 參考與演算法範圍，不能直接橫向排名。

- CULS 系列以單執行緒 ABC 為基準，沒有和其他組的多核 CPU 工作比。DAC 2023 那篇有勘誤：原本的 ABC 沒開編譯最佳化，重編後 `resyn2` 由 45.9 倍降為 26.4 倍，`b` 由 14.8 倍降為 6.0 倍。
- 作者自己的資料也有 GPU 較慢的例子：很深的 `hyp_8xd` 做 balance，GPU 86.6 s，ABC 66.6 s。
- 多核 CPU 的工作（Possani ICCAD 2018、DACPara 2.0 等）宣稱 28–53 倍，但當時找不到公開程式，無法在同一台機器比。

## 公開工具實測：等價檢查與合成 baseline

想用 GPU 做 AIG 等價檢查或找 GPU 合成 baseline 時先看。結論（2026-10-26）：試過的公開 GPU 工具都沒有比 ABC `&cec -y` 快。

| 工具 | 結果 |
|---|---|
| ABC `&cec -y` | 1–3M AND 的等價電路對 4–7 秒證完 |
| fastLEC（MIT，CUDA） | 「最佳化前後」的電路對一個都沒證出來；83k AND 就 600 秒逾時；1.5M AND 的一對用到約 125 GB 主機記憶體後被殺掉。判定不等價是對的，0.5–31 秒 |
| ParaFROST（GPU SAT） | 小案例約 26 秒，ABC 0.15 秒；大型 miter 900 秒沒答案 |
| CULS 的 GPU CEC 引擎 | 沒有開源，執行檔要寄信索取 |
| gpu-transduction（DATE 2026） | 16 個輸入的範例可跑；一般 EPFL 規模的 6 個電路全部崩潰，256 個輸入的在 `TrMan::load` segfault。它做的是 permissible function，不是 rewrite 類的局部替換 |

- 共用主機上跑 fastLEC 前先限制記憶體。
- `&cec -y` 對不等價的電路只回 UNDECIDED，要和 `-x` 或一般 `&cec` 同時跑，取先有結論的。
- GPU CEC 論文的加速比是和預設的 `&cec` 比，不能套到 `-y`。
