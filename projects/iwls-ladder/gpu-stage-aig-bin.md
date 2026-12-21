---
title: IWLS ladder GPU 階段排錯與 AIG_BIN
scope: projects/iwls-ladder
status: active
updated: 2026-12-22
tags: [IWLS, AIG, GPU, polish_compare, AIG_BIN, athena]
---

其他 IWLS 作業見：[合成方法與 Wiki](iwls-ladder-methods-and-wiki.md)、[面積掃描手法](iwls-ladder-area-sweep.md)、[前緣與計分驗證](iwls-ladder-front-scoring.md)、[舊對話紀錄位置](iwls-ladder-transcript-locations.md)。

## GPU 階段被誤判成本機沒有 GPU

`iwls-ladder` 的 GPU 階段 `scripts/polish_compare.py` 有兩份副本，行為不同，先確認跑的是哪一份：
- `~/iwls-contest/scripts/` 這份從 `$AIG_BIN` 找引擎（預設 PATH 上的 `aig`），沒有主機檢查。
- `~/aig-round6/iwls-sem/scripts/` 那份是舊版，`DEFAULT_AIG` 指向 valkyrie 的 worktree build，而且第 167 行有硬寫的主機白名單 `("valkyrie", "cthulhu", "mazu")`。在 athena 會直接 `parser.error("GPU runs need a GPU host ...")`。

athena 有 CUDA 建置的引擎 `$HOME/AIG/build/aig`，但 PATH 上沒有 `aig`。用新版副本又沒設 `AIG_BIN` 時，子程序會出現 `[Errno 2] No such file or directory: PosixPath('aig')`，`jobs.tsv` 記成 `gpu_error`、0 candidates。遇到 `gpu_error` 先檢查這一行，再下結論。

正確跑法：

```sh
AIG_BIN=$HOME/AIG/build/aig python3 scripts/polish_compare.py run/sel.tsv run/gpu-x --caps vbs6
```

驗證方式：
- `jobs.tsv` 的 status 要是 `ok`、`verified` 等於 `candidates`。
- `nvidia-smi` 應看得到 RTX 4090。
- 引擎的 CUDA 連結用 `ldd $HOME/AIG/build/aig | grep cudart` 確認。

實測 udiv 的 ex265/267/269 三個前緣種子，3.4 GPU 秒就讓 ex267 前緣 381@10→356@10、ex269 2424@14→2256@14。

## GPU 主機與鎖

GPU 主機是 valkyrie / mazu / cthulhu / athena。鎖 `/tmp/aig-ge-gpu.lock` 是每台機器各自的檔案，只互斥同一台機器上的 worker，跨主機不互斥。

## 收 GPU 點與前緣記錄

- 前緣記錄用 `scripts/front_report.py`，只讀已登記的 `points.tsv`，不寫入，產出 `FRONTS.md` / `FRONTS.tsv`。每題每個深度上的最小 AND、是哪個 `src`（家族/旋鈕/GPU 分支）做的，分數與 `fam_gap.py` 同一算法。
- 收 GPU 點用 `scripts/import_gpu.py <rundir> [--prefix P]`。預設把 `src` 記成 `P/<分支>`，P 取自 run 目錄名（`run/gpu-udiv` → `gpu-udiv`），已存在的檔案會跳過。之前硬寫 `gpu-mulsq/` 的來源標記錯誤已修掉。
- 登記點的檔案必須放在共用 home，不能留在 /tmp。`ladder/ex275/points.tsv` 曾有 25 個點指向 `/tmp/isq/`（session 暫存），只有 athena 有，別台跑 GPU 會 `seed is missing` 整批失敗；已搬進 `ladder/fam/ex275/aig/isq/` 並改寫路徑。

## 每家族收工前的 GPU 掃描

每個家族收工前，把前緣最淺幾階丟進 `--caps plus` 與 `vbs6` 各掃一次，不要因為產生器已經做完就跳過。

- 2026-12-14 補跑 fp8、dot/矩陣/FMA、isqrt 共 20 題（每題前緣最淺 4 階、78 個種子），只花 193 GPU 秒、1850 個候選全數 `&cec` 通過，家族平均從 60.95/74.37/77.05 升到 64.71/79.59/77.52（合計 +66.12）。
- 增益集中在淺段已經是手工解、中深段還沒 GPU 收面積的題（ex251 +13.61）。淺段本身就在下限的家族（isqrt 的 cofactor）只有 +0.47。

## GPU 與 seed 的檢查點

- 評估語意 seed 時，先用固定 VBS 檢查它能改善哪些深度。單一算式的面積估計不能排除整個函數。
- 做多架構 seed 篩選時，即使被舊前緣支配，也先保留每種不同資料路徑的代表做 GPU 深度掃描。使用同一份固定 VBS，分開比較原始生成、ABC 重映射、GPU 和跨輸出合併的效果。
- 若某一深度的面積突然差十幾倍，先量各輸出各自的深度，試 `gen/cone_portfolio.py` 在深度上限內選擇不同來源，按共享後的 AND 聯集計價，再跑全電路 `&cec`。這種混合會沿用舊 seed；若來源已包含本輪 GPU 輸出，分析時不能算在 GPU 前的增益。
- 第六輪逐一把每顆 seed 的 GPU 輸出加回原基準時，19 題存在原先受支配卻能反超的候選。
