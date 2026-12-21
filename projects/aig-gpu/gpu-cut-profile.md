---
title: AIG 深窄圖先拆 kernel 時間與 launch 次數
scope: projects/aig-gpu
status: active
updated: 2026-12-22
tags: [AIG, CUDA, EPFL, Nsight]
---

看到 EPFL hyp 的 GPU cut 列舉慢，先用圖的 AND 層數、各層寬度與 Nsight 的分 kernel 時間定位，不要只看 launch 次數。hyp 有 24,801 個 AND 層。一輪分析與 cut 的 launch 總數是 627，其中 cut 是 242 次。窄層的 cut kernel 本身約耗 937 ms，寬層 cut kernel 約 14 ms。只減 launch 數無法處理窄層內的相依合併。

## 量測方法
- 擷取時用 `nsys profile --trace=cuda --sample=none --cpuctxsw=none --cuda-memory-usage=true --export=sqlite`。
- 依 kernel 名稱統計 `CUPTI_ACTIVITY_KIND_KERNEL` 的次數與 `end - start`。
- 另量暖跑 wall time、搬運和顯存。
- 同時放一張寬圖做對照，例如 multiplier ×16，避免把窄圖改快時拖慢寬圖。

## CPU 混合路徑的門檻
- CPU 混合路徑在 hyp 勝出。保守條件是至少 1,024 個 AND 層，且平均每層 AND 不超過 32。寬圖沿用 GPU。
- 這個門檻是在 RTX 4090 上比較單 block 融合、平行合併 cut 配對與 CPU 列舉後定的。
- 門檻原為 16。複製後的 hyp ×2 有 24,801 層、428,670 個 AND，平均層寬 17.28，超過 16，因此門檻調為 32。門檻調整後，CPU 分析與 cut 一起上傳，不必重複計算裝置分析。
- hyp ×2 在 GPU 上以 warp 平行合併 cut 後約 455 ms。它是否快過 CPU 混合路徑，取決於主機可用的 CPU。

## 共享主機與 GPU 鎖
- 共享主機滿載時，wall time 會波動。須清楚標明波動，並同時列出 CUDA event 或 Nsight 時間。
- 共享主機上記錄負載，取多次樣本的最小值。
- GPU 與 gpuls 都要逐圖取同一把鎖。
- 共用 GPU 時，一般量測用 `flock /tmp/aig-ge-gpu.lock timeout --kill-after=15s 180s COMMAND`，把 timeout 放在 flock 內。配額從取得鎖才開始計算。sanitizer 的 timeout 依預期時間延長。

## 暖跑的計時方式
- 同一個程序先執行一次相同改寫作為暖機。
- 每個樣本重新讀入同一張圖，從送出改寫指令計時到收到完成標記。
- 讀圖、`stats`、寫檔都放在計時區間外。
- 冷跑與暖跑分開記錄。
- 跨程序扣掉 read-only 時間，仍會把第一次 CUDA 初始化與配置攤進暖跑。

## 暖機的 learned capacity
- 重複 `read` 只會暖檔案讀取。在 `dbdf73d` 的 twenty 雙鏈 Nsight 中，首鏈每個模式各啟動兩次 `evaluate_refactor_roots`，重讀後每個模式各一次。
- `refactor` 和 `refactor -z` 的 learned capacity 必須各實際執行一次才會暖起來。
- AIG 的 GPU `reset()` 只清除快照，保留 evaluator 的兩個密度紀錄。
- 優化首次容量時，分別報首鏈、第二鏈與 kernel 次數。

## Nsight Compute 回報 ERR_NVGPUCTRPERM
- 回報 `ERR_NVGPUCTRPERM` 時，用原版 Nsight Systems 找出暖鏈中最慢的 launch。
- 再用另外建置的診斷版，只對該層取樣。取樣會改 register 數，所以效能數字要用未插樁版量。
- 插樁法能定位程式路徑。L1／L2 hit rate 與實際 occupancy 仍要用硬體計數器。
- `enumerate_wide` 的插樁結果見 [enumerate_wide 與 warp lane 效能](gpu-cut-warp-lanes.md)。
