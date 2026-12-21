---
title: CPAchecker issue 166 Python classifier environment
project: swear01/cpachecker
scope: projects/cpachecker
tags: [vguide, issue166, python, z3, reproducibility]
status: active
created: 2026-09-02
updated: 2026-12-22
---

# 研究用 Python 環境必須可重建

症狀：系統 release upgrade 後，研究腳本依賴的 host Python packages 不見了；裸 `python3` 會先命中 `/opt/miniconda/bin/python3`。這不是可重現的執行入口。

## 根因

- 舊研究腳本沒有 requirements 或 task-local venv，直接依賴 host `python3`。
- 2026-08-22 Ubuntu release upgrade 移除了 Python 3.10、`python3.10-venv` 與其 library packages，改用 Python 3.14。原 interpreter-bound packages 不會自動跟著升級。

## 固定環境與重建

- Canonical spec：`<remote-home>/cpachecker-experiments/runs/issue166_semantic_precision_census_20260901/PYTHON_ENVIRONMENT.md`。
- venv 是同目錄的 `.venv`，interpreter 是 `/usr/bin/python3.14`（重建時為 Python 3.14.4）。
- 唯一第三方 dependency：`z3-solver==5.1.0.0`，import name 是 `z3`。
- `requirements.txt` 是 source of truth。`.venv` 是可丟棄的 build product，可能已被刪除，使用前先重建。
- 呼叫時顯式用 `.venv/bin/python`，不要依賴 activation 或裸 `python3`。
- 相關 #166 與 reused #138 Python files 的其他 imports 全是 stdlib 或 local modules。Shell formal harness 的 Bash/coreutils、Git、OpenSSH、`jq`、`taskset`、`timeout`、`mpstat`、JDK 21 與 CPAchecker 是 host/runtime dependencies，不放進 Python venv。

## 重建後的檢查

- `z3.get_version_string()` 應為 `5.1.0`；`uv pip list` 應只有 `z3-solver 5.1.0.0`。
- 跑 reused issue138 `test_census.py` 與 issue166 `test_schema11_controls.py`。
- 跑 `prefreeze.py self-test` 與 `formal_retry.py self-test`。
- 所有文件列出的 shell host tools、JDK 21 與 CPAchecker launcher 都要存在。

## 規則

- 研究用 Python solver 腳本必須把 interpreter、exact dependency 與 rebuild/test commands 記在 artifact root。
- 系統 release upgrade 後，先重建 task-local venv。不要把 host site-packages 當成研究 provenance。
- 重建或使用 Python 分析環境不等於啟動 CPAchecker formal run。
