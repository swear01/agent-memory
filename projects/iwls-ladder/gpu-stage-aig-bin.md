---
title: IWLS ladder 的 GPU 階段被誤判成「本機沒有 GPU」
scope: projects/iwls-ladder
status: active
updated: 2026-12-14
tags: [IWLS, AIG, GPU, polish_compare, AIG_BIN, athena]
---

`iwls-ladder` 的 GPU 階段 `scripts/polish_compare.py` 只從 `$AIG_BIN` 找引擎，預設值是 PATH 上的 `aig`。athena 有 CUDA 建置的引擎 `$HOME/AIG/build/aig`，但 PATH 上沒有 `aig`，於是沒有設 `AIG_BIN` 時子程序直接 `[Errno 2] No such file or directory: PosixPath('aig')`，`jobs.tsv` 記成 `gpu_error`、0 candidates。2026-12-14 的 udiv session 因此寫下「athena 無 GPU、腳本拒收非 GPU 主機」——兩句都不成立：腳本沒有任何主機檢查，athena 是 RTX 4090（driver 620.70.10、CUDA 13.5、24 GB）。

正確跑法，並在 `gpu_error` 時先檢查這行再下結論：

```sh
AIG_BIN=$HOME/AIG/build/aig python3 scripts/polish_compare.py run/sel.tsv run/gpu-x --caps vbs6
```

驗證方式：`jobs.tsv` 的 status 要是 `ok`、`verified` 等於 `candidates`；`nvidia-smi` 應看得到 RTX 4090；引擎的 CUDA 連結用 `ldd $HOME/AIG/build/aig | grep cudart` 確認。實測 udiv 的 ex265/267/269 三個前緣種子，3.4 GPU 秒就讓 ex267 前緣 381@10→356@10、ex269 2424@14→2256@14。

GPU 主機是 valkyrie / mazu / cthulhu / athena；鎖 `/tmp/aig-ge-gpu.lock` 是每台機器各自的檔案，只互斥同一台機器上的 worker，跨主機不互斥。`PLAYBOOK.md` 原本只列前三台，這是誤判的另一個來源；已補上 athena 與 `AIG_BIN` 說明。

前緣記錄用 `scripts/front_report.py`（只讀已登記的 `points.tsv`，不寫入），產出 `FRONTS.md` / `FRONTS.tsv`：每題每個深度上的最小 AND、是哪個 `src`（家族/旋鈕/GPU 分支）做的，分數與 `fam_gap.py` 同一算法。
