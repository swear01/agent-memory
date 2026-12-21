---
title: AIG CUDA 增量建置、memcheck 與非法記憶體的排查
scope: projects/aig-gpu
status: active
created: 2026-12-21
updated: 2026-12-22
tags: [AIG, CUDA, build, memcheck, ninja]
---

CUDA 增量建置出怪異結果，或 memcheck 報非法記憶體時，先確認建置與試編的命令，再排查程式。

## 增量建置的 CPU 路徑崩潰或舊 kernel 行為
- 更動 CUDA 共用類別或 `.cuh` 後，若增量建置出現 CPU 路徑崩潰或舊 kernel 行為，先確認每個引用它的 `.cu` 確實重編。
- 再以乾淨建置驗證。

## CUDA 共用類別佈局改變後的相依
- 若增量建置回報 `GPU cuts require analysis of the current graph`，用 `ninja -C <build> -t deps src/gpu/CMakeFiles/aig_gpu.dir/cuts.cu.o` 檢查該物件是否登記 header 相依性。
- 曾見增量目錄回報 `#deps 0`，乾淨目錄重編全部 CUDA 物件後才通過 CTest。
- 保留乾淨建置作為量測基準。

## 多字真值表遞迴搬進 kernel 後的 illegal memory access
- 把多字真值表的遞迴分解搬進 CUDA kernel 後若出現 `illegal memory access`，先用 Compute Sanitizer memcheck 跑能強制走裝置的最大葉數 fixture。
- AIG refactor 在 RTX 4090、CUDA 13.5 上的錯誤是 `isop_word` 堆疊溢位。
- 提高 CUDA stack limit 可用來驗證診斷。有界的顯式工作堆疊則能保持預設 runtime 設定。
- 完成後重跑最大 cut、run 後換指令與回讀的測例，並在量測使用的 Release 組態再跑一次 memcheck。

## 單一 CUDA 物件重連後的版面不一致
- 從 `05a8a2a` 移除 `resub_fanouts_` 後，用單一 CUDA 物件重連 AIG 效能原型時，若改過 `CandidateEvaluator` 或其他共用類別的欄位，連結輸入必須整組取自同一個版面。
- 從 05a8a2a 移除 `resub_fanouts_` 後，若混用先前保存的 GPU 靜態庫與重編過的主程式物件，讀圖成功，但第一步 `resub` 會回報 `clear candidate marks: invalid argument`。
- 改用同一版標頭、主程式物件與 GPU 庫後即通過。
- 切換版面前先保存完整基準執行檔。切換後用整合版重連實驗，先核對指令狀態與 stats，再讀 Nsight 數字。

## 單檔試編與 resub 越界
- 追查 GPU resub 的非法記憶體讀取時，先確認單檔試編用的是 `ninja -t commands aig` 裡 resub.cu 自己的命令，不要套 analysis.cu 的旗標。
- 試編若漏掉 `--expt-relaxed-constexpr` 和該檔的 register 上限，編譯會出現 #20013-D。
- 這個案例是 ethernet 讀入後跑 balance，再跑 resub -K 6，memcheck 報越界。
- 恢復兩項選項後，同一案例和正式 CMake 建置都通過 memcheck。
- 不同版本的 register 上限會改變，應直接查該版命令。

## 共用 NFS 工作樹的量測
- 跨機共用 NFS 工作樹時，若量測仍出現改動前的特徵，從要測的提交用 `git archive` 建置到量測機本地的新目錄。
- 記錄提交與執行檔的 SHA-256，再用能區分舊版的案例驗證。
