---
title: Google Colab CLI GPU jobs
scope: tools/colab
tool: colab
status: active
updated: 2026-12-28
---

# Google Colab CLI (GPU jobs)

- Official: https://github.com/googlecolab/google-colab-cli
- 安裝：`uv tool install google-colab-cli`（以下多在 v0.7.5 實測）。
- Auth 使用 gcloud ADC：
  `gcloud auth application-default login --scopes=openid,https://www.googleapis.com/auth/cloud-platform,https://www.googleapis.com/auth/userinfo.email,https://www.googleapis.com/auth/colaboratory`
- 0.8.1 也可以不用 ADC：執行 `colab sessions`，開啟印出的網址授權，把授權碼貼回同一個終端機（不要貼進對話）。用 `colab logout` 清除。

## Usage
- One-shot: `colab --auth=adc run --gpu A100 script.py`。會建立 session、執行並自動停止。
- Persistent: `colab new -s NAME --gpu A100`、`colab exec -s NAME -f file`、`colab stop`。
- **Always stop sessions**（they burn compute units）。

## 額度與單價
- Google AI Pro：每月 200 compute units。H100 需要 AI Ultra。試用會員不含。
- **單價會變，開機後先查實際扣點再估時間。** A100 曾量到每小時 5.3、9.59、13.10 CU（最後一個是 80 GB 顯存、12 vCPU，2026-12-24），可能是規格不同；L4 是 2.73。
- 先短測每種 GPU「每 CU 完成多少工作」。以 13.10 對 2.73 算，A100 要快 4.8 倍才打平。CPU 模擬與 GPU 運算輪流等對方的工作（例如強化學習），換更強的 GPU 只加快其中一段；測速時一起記錄 GPU、顯存和 CPU 使用率。
- 程式先在便宜或本機的 GPU 上調好再開 A100。

## 平行跑
- 可拆開的工作可一次開多個 session 分段跑，各自跑完就 `colab stop`。compute units 按 VM 小時算，總量不變。
- Google AI Pro 下 **A100 同時最多 2 台**。第 3 台起回「Allocation refused (precondition failed)…」，沒有 HTTP 碼，不必再試。
- A100 開著時，L4 的申請曾一直被拒，A100 關機後才開成。要混用型號，先試再排程。
- `colab new --gpu A100` 可能連續十多次回 503，這段時間不扣單元。設重試上限，或改用 L4。

## `colab new --gpu L4/G4/A100` 一直回 HTTP 503
- 症狀：`POST /tun/m/assign` 約 30 秒後 `Service Unavailable`，同帳號的 T4 幾秒就配到，額度也沒少。這是 CLI 用的舊 tunnel API 的問題，重試 L4 通常沒用。
- 解法：改走官方 API `colaboratory.googleapis.com`。
  1. 在自己的 GCP 專案啟用 `colaboratory.googleapis.com`。原本含 `colaboratory` 與 `cloud-platform` scope 的 ADC 可以沿用，不必重新登入。
  2. 用環境變數 `GOOGLE_CLOUD_QUOTA_PROJECT=<專案>` 指定 quota project，不用改全域 ADC。
  3. CLI 要有 `--public-api`：1.0 版起內建，之前用 [PR #260](https://github.com/googlecolab/google-colab-cli/pull/260) 的分支，另裝一份並釘住 commit。
  4. 檢查：`colab --auth=adc --public-api test-public-api` 要顯示 `Public API ... OK`。
- `usage`（查額度）官方 API 沒有提供，要加 `--no-public-api`。
- 官方 API 仍可能因缺貨回 `Allocation refused (precondition failed)` 或 `NO_RUNTIMES`；有額度不保證配得到，程式要有換 GPU 或稍後再試的退路。
- 503 之後機器可能其實開著並繼續扣額度，在 `colab sessions` 顯示成 `[?]`。失敗後過一兩分鐘再看 `sessions` 和 `usage` 的 Active assignments，用 `colab stop -s <endpoint>` 停掉。
- 剛開好就回 `Connection was lost.` 是冷啟動連線逾時，重跑一次。

## Pitfalls
- Default auth is oauth2 → pass `--auth=adc`.
- Invalid `--gpu` value silently becomes A100.
- HTTP 400 on `new` = no access to that accelerator.
- **VM 會被提早收回，結果全丟。** 工作丟到背景、kernel 閒置時，約 20 多分鐘就被收走過（閒置是最可能的原因）；nohup 長工作也在 2–3.5 小時後發生，`colab sessions` 變空、`download` 回 not found。在 kernel 裡同步執行並持續輸出，每完成一組就 `download` 回本機，不要全部跑完才打包。
- `colab new` 加第一個 `exec` 可能超過 Claude Code Bash 的 120 s timeout 而移到背景。用 `run_in_background` 或 Monitor 等。
- 交給其他 agent 跑時，附上卡住多久就 `colab stop` 的上限，並定期用 `colab --auth=adc ls` 查看。
- VM 滿載時 `exec` 常回 `Connection was lost`／timeout，但 `download` 仍可用，輪詢進度用它較穩。

## Alternative
- Colab MCP: https://github.com/googlecolab/colab-mcp (needs an open browser notebook).

私人細節：私人庫 `profile/compute-run-preferences.md`
