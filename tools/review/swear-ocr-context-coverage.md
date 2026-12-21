---
title: Swear Review 的 OCR 規格背景與不完整結果處理
scope: tools/review swear-review and Open Code Review
status: backend fix merged and deployed; Spec2RTL integration canceled
updated: 2026-12-22
---

# Swear Review 的 OCR 設定、選檔與不完整結果

Swear Review backend 使用 Alibaba Open Code Review（OCR）。Oracle 上的 OCR 目前是 `1.14.11`（npm 全域套件），升級與 rollback 見 projects/swear-review/ocr-upgrade-fixture-capture.md。

## 背景文件

- `swear01/swear-review` 的 runner 會讀 `.opencodereview/background.md`。確認 realpath 在 repository 內且為一般檔案後，才傳入 `--background-file`。
- 越界的 symlink、dangling symlink 與目錄都不允許。
- PR head 的背景文件是 contributor 提供的資料，不能當成可信的 review policy。
- OCR 支援 `--background-file`。Swear 原本沒有傳入，不能因此推斷 OCR 沒有規格背景能力。

## 不完整結果的處理

- partial、nonzero exit 與 coverage failure 都視為不完整或失敗。保留 findings，但不覆蓋前一次成功的 full-review SHA。
- 不完整結果不能顯示成功 banner。
- Gate 關閉時，綠燈不代表沒有 findings。

## 選檔為零：`Review skipped: no items were selected`

- 用 `ocr review --preview --from <base> --to <head> --repo <dir>` 看每個檔案的 reason。這個指令不呼叫 LLM，可在合併前驗證選檔結果。
- reason 為 `unsupported_ext`：副檔名不在 allowlist。`.md`、`.command` 與 Godot 的 `.gd` 不在內；`.py`、`.sh`、`.v`、`.sv` 在內。
- reason 為 `default_path`：命中內建測試檔規則，包括 `**/test_*.py` 與 `**/*_test.py`。
- 以上兩項在 1.12.9 與 1.13.2 相同。
- 例：某 PR 只改 `tools/README.md`、`tools/adfp-chromium.command` 與 `tools/test_adfp_chromium.py` 時，三者全被濾掉。
- 修法是在 repo 加 `.opencodereview/rule.json` 的 `include`。`include` 可以繞過這兩個閘門，但不能繞過 secret 路徑與 `vendor/`、`node_modules/`。
- `include` 不是白名單。未命中的檔案仍照常篩選。
- 例：CVSD2026 的 `.opencodereview/rule.json` 為 `{"include": ["**/*.command", "**/test_*.py"]}`，Markdown 刻意不納入。
- `.gitignore` 先於 include 生效。被 ignore 的檔案（包括已 force-track 的生成輸出）仍可能不送審，include 無法覆蓋。spec2rtl 的 output ignore 必須另外處理。
- Markdown 與 `*_tb.sv` 不在預設選擇內，需要明確 include。
- 只改 `.gd` 或 `.md` 的 Godot PR 會整份 skipped。這類 PR 直接用 `/gemini review`。
- Spec2RTL 整合已取消，不要假設該 repo 已有上述 background、include 或 output ignore 設定。後續使用 Cursor Bugbot 的設定見 `tools/cursor/bugbot-pr-review.md`。

## OCR 版本與 app 設定

- 1.13.13 到 1.14.11 的行為差異：C/C++ 與 Rust 的測試、benchmark 路徑改為預設排除；`.mts/.cts/.cu/.cuh/.hip/.dhall` 原生支援；新增 cuda_hip、ruby、sql、dhall 內建規則。
- manifest、retry_report schema 與 app 用到的 CLI flag 沒有改變。
- `swear01/swear-review` 的 pin 已改為 1.14.11，並移除 CUDA/HIP workaround（`ocr-rules.ts`、`config/`、`--rule`）。OCR 現在原生選檔、套規則，並讀取專案的 `.opencodereview/rule.json`。
- 逃出 repo 的 rule.json symlink 現在只會得到 OCR 警告並被忽略，不再讓 review 失敗。
- Oracle 上的 app 要到下次部署才不再帶舊 workaround。
- code_search 回傳過大導致 partial 的問題見 tools/review/swear-ocr-code-search-context-overflow.md。

## Verilog 審查（OCR 1.13.5）

- 不需要額外 plugin。內建的 `.v`、`.vh`、`.sv` 對應 Verilog 與 SystemVerilog 規則，涵蓋 latch、位寬與 signedness、時脈與 reset、CDC、模擬與合成行為差異。
- 這些是模型 review 指引，不能取代模擬、lint、合成或形式驗證。
- `.opencodereview/background.md` 適合簡述已核准的時脈、reset 極性與同步方式、介面、延遲、位寬與 signedness 合約，並指向 tracked 規格與驗證檔。
- 建議長度不超過 2,000 字元。超過 8,000 字元會被拒絕。仍須按上面的信任界線核對內容。
- `tb_*.sv` 與 `*_tb.sv` 預設被 `default_path` 排除。`rule.json` 的 `include` 可以恢復這類排除，但不能恢復已被 `.gitignore` 過濾的檔案。
- 新增自訂 `rules` 會取代該檔案的內建規則。要保留 HDL 內建規則並補充 RTL 專案約束，設定 `merge_system_rule: true`。
- 官方來源：[Verilog 規則](https://github.com/alibaba/open-code-review/blob/v1.13.5/internal/config/rules/rule_docs/verilog.md)、[規則覆寫與選檔](https://github.com/alibaba/open-code-review/blob/v1.13.5/pages/src/content/docs/en/review-rules.md)、[背景文字限制](https://github.com/alibaba/open-code-review/blob/v1.13.5/cmd/opencodereview/background_file.go)。
- 只改 `.gd` 或 `.md` 的 Godot PR 也會整份 skipped，見上面選檔段落。
