---
title: 在伺服器或背景 runner 上用 Colab CLI：quota project 警告、uv tool list 卡住與 GPU 驗證
scope: tools/colab
status: active
updated: 2026-12-28
tags: [colab, gcloud, adc, uv, path]
---

- 登入要等人操作時，把等待中的登入程序放在 tmux（沒有就用 screen），再從瀏覽器完成。OAuth code 很快失效，不要貼進聊天。
- 確認真的拿到 GPU：`colab --auth=adc run --gpu A100 check.py`，在工作裡執行 `nvidia-smi`。結束後 `colab --auth=adc sessions` 應該是空的。CLI 可能沒有 `--version`。
- ADC 缺 quota project 的警告曾經不影響 `colab run`，不要當成授權或配額錯誤。
- `uv tool list` 可能卡在 cache lock，這時直接看 tool 目錄。

用法與配額見 [Google Colab CLI GPU jobs](google-colab-cli-gpu-jobs.md)。

私人細節：私人庫 `machines/hapi-fleet/language-toolchain-paths.md`
