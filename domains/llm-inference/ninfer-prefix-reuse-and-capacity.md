---
title: NInfer（RTX 4090）的 prefix 重用條件與 24 GB 容量取捨
scope: domains/llm-inference
status: active
updated: 2026-12-28
tags: [ninfer, kv-cache, prefix-reuse, qwen3.8, rtx-4090]
---

對象：`sergiuszm/ninfer-4090` 的 `rtx4090-port`，commit `b6172f24`，Qwen3.8-27B，`--max-concurrency 1`、`--kv-capacity 262144`、KV `rk4v4-e8`。換版本要重測。

## 什麼時候會命中

| 情況 | 結果 |
|---|---|
| 重送同一個 prompt | 命中 |
| 同一對話接著問 | 命中；43.5K tokens 幾乎全重用，首字時間 22.4 秒 → 0.23 秒 |
| 兩個獨立請求，前段相同、尾段不同 | 不命中，`cache=0 full_reset` |
| 多個長對話輪流 | 依文件推論都要重算，沒有實測 |

- 原因：模型有 recurrent state，要有 turn checkpoint 才能接續。所以**測 prefix cache 要用多輪續接**；用「同前綴、不同問題」的獨立請求測，會誤以為功能壞了。
- 保留的狀態是**每個 lane 一份**，不是全域 LRU。只有一個 lane 時，換對話就蓋掉前一份。
- `previous_response_id` 只保存對話內容，不保證 KV 還在。
- 沒有磁碟 KV cache，掛 volume 沒有用，程序重啟就全部消失。

## 容量與速度

- 262K context 的 KV 約 5.08 GiB，由進行中的請求和保留的前綴共用。
- 視覺功能約多吃 2.1 GiB，和「262K＋rk4v4-e8」放不進 24 GB。依 fork 的對照表，要開就得降到約 208K，或把 KV 降為 `rk2v4-e8`。
- 預填約 253K tokens 要 3.5 分鐘（約 1,190 tok/s），與官方數字相近，不是設定錯誤。閘道和客戶端的逾時要夠長。
- `--prefill-chunk` 從 1024 改 2048 只快 1.5–2%，卻多用約 170 MiB。

經 gateway 使用見 [Bifrost 加自架引擎](bifrost-gateway-tools-and-reasoning.md)。

私人細節：用 `qmd.sh --private` 搜尋「ninfer prefix reuse and capacity」。
