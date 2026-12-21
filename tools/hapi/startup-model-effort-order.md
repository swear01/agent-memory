---
title: "序列化 runtime mutation 不等於保證 model 先設定"
scope: tools/hapi
status: active
updated: 2026-12-22
---

# 序列化 runtime mutation 不等於保證 model 先設定

startup 的 `set_model` 與 `set_thinking_level` 都經 promise-chain mutex，但互斥只處理重疊執行，不保證 model 先於 effort 設定。

如果 effort 的合法值依賴 model，startup 應明確先完成 model 設定再處理 effort；還要核對呼叫入列順序與失敗處理。

此修法未驗證。不推論所有 mutex 都不保序，也不併入無關的 import 控制項。
