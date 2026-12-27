---
title: "Open Code Review：no items were selected、選檔規則與 Verilog"
scope: tools/review
status: active
updated: 2026-12-28
---

# Open Code Review：no items were selected、選檔規則與 Verilog

## `Review skipped: no items were selected`

用 `ocr review --preview --from <base> --to <head> --repo <dir>` 看每個檔案的 reason，不會呼叫 LLM。

- `unsupported_ext`：副檔名不在 allowlist。`.md`、`.command`、Godot 的 `.gd` 不在內；`.py`、`.sh`、`.v`、`.sv` 在內。
- `default_path`：命中內建測試檔規則，如 `**/test_*.py`、`**/*_test.py`、`tb_*.sv`、`*_tb.sv`。
- 修法：在 repo 加 `.opencodereview/rule.json`，例如 `{"include": ["**/*.command", "**/test_*.py"]}`。`include` 能繞過這兩關，但不能繞過 secret 路徑、`vendor/`、`node_modules/`。它不是白名單，未命中的檔案照常篩選。
- `.gitignore` 先於 `include`。被忽略的檔案即使已 force-track，也可能不送審。
- 1.13.13 → 1.14.11：C/C++ 與 Rust 的測試、benchmark 路徑改為預設排除；新支援 `.mts/.cts/.cu/.cuh/.hip/.dhall`。

## 背景文件

- 用 `--background-file` 傳入規格背景。建議 2,000 字元內，超過 8,000 會被拒絕。
- PR head 裡的背景文件是貢獻者提供的資料，不是可信的審查規則。包成服務時，確認 realpath 在 repo 內且是一般檔案，拒絕越界的 symlink。

## Verilog／SystemVerilog

- `.v`、`.vh`、`.sv` 有內建規則，涵蓋 latch、位寬與 signedness、clock／reset、CDC、模擬與合成差異。這是給模型的指引，不能取代模擬、lint 或形式驗證。
- 自訂 `rules` 會取代該檔案的內建規則；要保留就設 `merge_system_rule: true`。
- 官方來源（v1.13.5）：[Verilog 規則](https://github.com/alibaba/open-code-review/blob/v1.13.5/internal/config/rules/rule_docs/verilog.md)、[規則覆寫與選檔](https://github.com/alibaba/open-code-review/blob/v1.13.5/pages/src/content/docs/en/review-rules.md)、[背景文字限制](https://github.com/alibaba/open-code-review/blob/v1.13.5/cmd/opencodereview/background_file.go)

私人細節：用 `qmd.sh --private` 搜尋「自動審查服務 維運 引擎」。
