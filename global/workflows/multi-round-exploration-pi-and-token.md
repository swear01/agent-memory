---
title: 多輪探索的 Pi 子 agent 分工與續跑省 token
scope: global/workflows
status: active
created: 2026-11-17
updated: 2026-12-22
tags: [pi, deepseek, token, orchestrator, iwls, subagent]
---

# 多輪探索與 Pi 子 agent 分工

依使用者在 IWLS 多輪探索中的經驗，DeepSeek V4.1 Flash 執行力強，複雜推理較弱。可考慮用 Pi 啟動 Flash 子 agent，交辦有明確步驟的實作、批次實驗和測試。交代檔案範圍、輸入、預期產物和驗收指令。主 agent 或強推理模型負責架構選擇、困難除錯與最終驗收，整合前用測試或等價檢查複核。

續跑時依節省 token 的潛力優先處理以下項目。

1. 久置且上下文很長的子 agent 若重新載入成本高，優先開新 thread。交接目標、最佳結果、已試方向、產物路徑和驗證指令。
2. 依上一輪增益或新假設選擇要續跑的方向，避免每輪喚醒所有舊 agent。
3. 用腳本批次產生、驗證、評分和篩選候選，只回報改善與例外。
4. 每輪留下精簡摘要，供主 agent 在上下文過長時接續。限制工具輸出，合併重複的 issue 更新。

用[分執行緒用量](../../tools/llm/token-usage-by-agent.md)比較續跑首筆未快取輸入、整輪輸出與通過驗證的成果。
