---
title: Swear Review OCR 升級時的 contract fixture 擷取方法與陷阱
scope: projects/swear-review
project: swear-review
status: active
created: 2026-10-20
updated: 2026-12-22
tags: [swear-review, ocr, open-code-review, fixtures, upgrade, gateway]
---

## 升級 OCR 版本

- **啟動時報 `tools_file` validation，或 YAML 已改版本但服務仍跑舊版。** 1.13.8 移除了 `--tools`，目前 adapter 會拒絕舊工具檔欄位，部署前要移除 prod 的 `ocr.tools_file`。Oracle 的 `ocr.version` 只是標籤，要核實 PATH 的 `/usr/local/bin/ocr` 及服務 startup log。1.13.13 的 process native 名稱是 `opencodereview`，CLI 仍是 `ocr`。
- Unknown JSON 欄位（如 groups、retry_report、thinking）不要自行當成 contract break；要驗 status、coverage、classification、run_failure。
- **忙碌時段等不到佇列空檔就想直接安裝。** 先用 `npm install --prefix <scratch>` 裝新版做回歸重播，不碰 `/usr/local/bin/ocr`。之後用遠端腳本迴圈等「DB 無非終態 job 且無 `opencodereview review` 程序」，再 `sudo npm install -g @alibaba-group/open-code-review@<ver>`、改 `ocr.version`，然後等下一次空檔才重啟。
- **服務看似 idle 或 health 綠就報完成。** 在 Oracle 用唯讀 DB 確認 `review_jobs`／`review_runs` 無 queued/running，並檢查 OCR 程序；累計 metrics 不能代替。保留 OCR 全域目錄、app dist、config 與 DB 備份，再升級 build/runtime，核對 startup 及 health/ready。用 open PR 的真實 full review 核版本、terminal coverage 與結果；已合併 PR 上的指令不會建立 job。
- Rollback 要同時復原 binary、app revision/dist 與 config，重啟後再驗。

## 抓 fixture

- **抓 fixture 時看到 404 或 MissingSessionID。** 用 `npm install --prefix <scratch> @alibaba-group/open-code-review@<ver>`，platform binary 由 optionalDependencies 裝。沿用 runner 的隔離 HOME、`OCR_NO_UPDATE=1`、`--concurrency 1 --format json --audience agent --timeout 15` 與本機 gateway。設 `OCR_USE_ANTHROPIC=false`，避免把 `/v1/messages` 接到 OpenAI 路徑。本機 gateway 要依現行設定帶 session header。清理 fixture 的 comments、code、thinking 與私人資訊。
- **Cancelled 沒有 JSON，partial 變成全 failed。** 只向 native child 送一次 SIGTERM；group SIGTERM 可能由 shim 再送一次，導致丟失 stdout。Partial 用三個可拆 group 的獨立目錄做 fixture。1.13.13 的 50K budget 在 dispatch 前會全部失敗，120K 可作 fixture 起點。Failed 用本機 500 stub 產生，skipped 用純 README 改動產生。
- 1.13.12 起，complete、skipped 與 budget-only partial 結束碼為 0；failed、quota、cancelled 為 1。要先解析 stdout，不能只靠 RC 判定所有 groups。

## Review 結果判讀與重啟

- **大 PR 的 item timeout 或 compression exhausted。** 先查逐 item manifest、部署版本、工具與 `code_search` 回應尺寸，再確認 gateway 的獨立 inference 與精確 PR head。Check 綠只代表 review 有執行，還要讀實際 findings。小 diff 的 deadline 錯誤見 [timeout 與 effort 設定](review-timeouts-and-gateway-effort.md)。
- **重啟 Swear Review 後，進行中的 review 會重跑。** `bbcc652` 之前的版本，`recoverStaleJobs` 把 job 改回 queued 但沒清 `workspaces/job-N`，重啟後會因殘留的 `workspaces/job-N` 導致 `git clone` 報 `already exists`，且要手動重新留 `/swear-review`。`bbcc652` 之後會在 checkout 前清掉同一 job 的舊資料夾。等佇列空才重啟，在忙碌時段可能等不到空檔（曾等了 110 分鐘都沒有）。
