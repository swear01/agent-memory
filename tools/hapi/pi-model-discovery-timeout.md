---
title: HAPI 顯示「Pi model discovery timed out」：15 秒探測上限與 Pi 冷啟動
scope: tools/hapi
status: active
updated: 2026-12-28
tags: [hapi, pi, model-discovery, timeout, cold-start, extension]
---

# HAPI 顯示「Pi model discovery timed out」

- 錯誤來自 HAPI，不是 Pi。開 Pi session 前，runner 會先在背景啟動一次 Pi 問模型清單，超過寫死的 15 秒就報錯。結果快取 60 秒。
- 位置：`cli/src/modules/common/piModels.ts` 的 `PROBE_TIMEOUT_MS = 15_000`。先看你用的版本是否已改。
- 在一台 Mac 上實測（0.30.7.7 維護版）：不載入擴充 0.54 秒，平常設定熱啟動 2–3 秒，冷啟動約 9 秒。冷啟動又遇到機器忙時才會逾時（由計時推論，沒有當場抓到）。先等幾秒重試。
- 舊版 runner 從 `/` 啟動 Pi 時要 16.8 秒，必定逾時；改成從家目錄啟動就好。
- **不要在探測時加 `--no-extensions`。** 擴充會改模型清單，關掉後清單就錯。
- 可行的修法是放寬上限（例如 45 秒），不必刪擴充。這個修法沒有實測。
