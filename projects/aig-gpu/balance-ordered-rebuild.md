---
title: AIG GPU balance 的動態到達層數與暖跑顯存
scope: projects/aig-gpu
status: active
updated: 2026-12-04
tags: [AIG, CUDA, balance, profiling]
---

GPU `balance` 去掉長樹回退時，先用 sixteen 之類高共享圖對照單算子 AND 與深度。固定用舊快照的層數與雜湊配對，即使加一批，仍可能比 CPU 重建大得多。以正相唯一使用者劃分 AND 樹，沿原拓撲依賴等各個邊界就緒，用已重建的實際到達層數及共用雜湊配對，可保住共享。最淺葉找不到可重用配對時，可探查下一個同層葉，保留最小層數。EPFL 的窄深圖仍須單獨量，全部改用拓撲重建曾使 sqrt×8、hyp 整鏈慢一倍以上，所以小型短樹維持既有裝置路徑。

RTX 4090 上測完整 `resyn2` 時，至少在同一 CLI 程序重讀輸入做一個暖樣本。首次完成仍可能在第二次分配失敗。balance 的拆樹工作區用前綴和分配葉子區段，並和其他 pass 共用候選儲存，可避免留住另一份按全圖上界配置的替換記錄。驗證時分開記單算子與整鏈，存各樣本 AND、深度、位置 CEC 結果與顯存峰值。 [AIG PR #63](https://github.com/swear01/AIG/pull/63)
