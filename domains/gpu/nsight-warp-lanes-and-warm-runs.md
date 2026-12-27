---
title: Nsight 判讀：熱點占比高估收益、活躍 lane 與速度相反、暖跑計時
scope: domains/gpu
status: active
updated: 2026-12-28
tags: [CUDA, Nsight, warp, occupancy, benchmark]
---

## 活躍 lane 不等於速度

- 每條 warp 指令的平均活躍 lane 下降時，occupancy 可能上升，整批反而更快。同時看活躍 lane、實際 occupancy、eligible warps 和未插樁的時間。
- 活躍 lane 偏低時，分開測「輸入太小」和「同一 warp 的工作不相似」：把同一輸入的多份獨立副本依序串接，和交錯排列比較。交錯也會改變記憶體區域性，不要把合成案例的加速比套到真實輸入。

## 熱點比例不是可省的時間

停頓取樣和指令占比會高估收益，因為一個 warp 在等時，其他 warp 仍在發指令。實例：

- 某一行占 37% 指令、平均只有 5.3 條活躍 lane，改掉後 kernel 只快 5.5%；占 25–47% 取樣的相依載入，改掉後快 3–6%。
- 發射槽約 79% 忙碌時，把 warp 層級的線性掃描改成 shared memory 裡的 hash set，快 26%。發射槽已滿時，減少工作量才有大收益。
- 卡在記憶體延遲時，調 `__launch_bounds__` 多半持平或變慢。一次發多筆讀取來遮延遲會增加暫存器、降低 occupancy，曾由 205 變成 277 ms。

## 查 long scoreboard

- `RmProfilingAdminOnly: 1` 不一定代表不能用，先實跑。回 `ERR_NVGPUCTRPERM` 時改用 Nsight Systems，或另外建置加 `clock64()` 的診斷版；插樁會改 register 數，效能數字仍用原版。
- 以同旗標加 `-lineinfo` 編譯，再用 `ncu -i <report> --page source --print-source cuda,sass --csv` 彙整 `stall_long_sb`，排除原始碼小計列。標到的是等待資料的指令，要沿相依關係找回載入點。

## 暖跑計時

- 同一程序先跑一次相同工作，再重讀輸入計時。只重複讀檔不會暖到依執行結果學到的緩衝區容量。
- 不要用「總時間減去只讀檔的時間」當暖跑：CUDA 初始化和首次配置仍在裡面。
- 共用 GPU 用 `flock` 序列化時，把 `timeout` 放在 `flock` 裡面，等鎖就不會吃掉配額。

私人細節：用 qmd.sh --private 搜尋「AIG Nsight warp」
