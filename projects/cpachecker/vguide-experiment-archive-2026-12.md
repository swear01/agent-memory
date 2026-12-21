---
title: CPAchecker VGuide 實驗目錄瘦身與歸檔後的讀取方式
project: swear01/cpachecker
scope: projects/cpachecker
tags: [vguide, experiments, archive, zstd]
status: active
created: 2026-12-15
updated: 2026-12-22
---

# 實驗目錄瘦身與歸檔後的讀取方式

## `~/cpachecker-experiments` 已瘦身（2026-12-15）

- 已刪除 solver/JNI libs、jar、`.venv`、`lib/native`、`cfa.dot`、CPAchecker `Report.html`／`Counterexample.*.html`、`source.tar` 與 runtime tarball。
- 其餘超過 1M 的檔案（如 `refinements.jsonl`、`task_summary.json`、`REGISTRY-DIRECT.json`、`CPALog.txt`、`cpa.log`、benchexec table）原地壓成 `*.zst`，用 `zstdcat` 讀。README 與各 `REPORT.md` 不變。
- 舊報告的 runnable checker 讀原始路徑會失敗，要先對對應檔案 `zstd -d`。被刪的 runtime 和 viewer 需從 cpachecker repo 重建。

## 研究資料歸檔（2026-12-16）

- 查舊 issue 的本機證據路徑時，先在共用 home 的 `~/Documents/archive/` 執行 `sha256sum -c cpachecker-experiments.tar.zst.sha256`。
- 用 `tar --zstd -xf cpachecker-experiments.tar.zst -C <task-dir>` 解到已有的任務目錄。解出的 `cpachecker-experiments/` 保留論文、清單、結果、日誌、分析腳本與後期報告；個別檔案仍可能需要 zstd 解壓。舊絕對路徑對應到解壓根目錄。
- 此次捨棄了 `runs/` 下的 `refinements.jsonl` 和 `refinements.jsonl.zst`、生成的 `cfa__*.dot`、Java class、Python 快取及舊鎖檔。若分析依賴逐步軌跡，先查 `reports/` 或 `records/` 是否有獨立證據；缺資料時註明重現限制。GitHub issue 摘要與 Zenodo 早期版本都無法還原所有本機紀錄。
