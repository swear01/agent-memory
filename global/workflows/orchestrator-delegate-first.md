---
title: Orchestrator session 先把任務交給子 session
scope: global/workflows
status: active
updated: 2026-12-16
tags: [orchestrator, delegate, start_session, subagent, sonnet, pi, deepseek, token]
---

# Orchestrator session 先委派

2026-11-17，使用者明確要求記住：當 session 擔任 orchestrator 時，使用者交辦的任何任務，第一步先交給子 session（Claude Desktop `start_session`，`model: "claude-sonnet-5-5"`、`context: "fresh"`）。主 session 只負責協調、整合與回報。

例外：單一工具呼叫就能解決，或已接近完成的事，直接在原 session 做。

相關：一般 subagent 分工見 [強制 subagent 用 Sonnet](../../tools/claude-code/subagent-model-force.md)。

## 多輪探索與 Pi 子 agent 分工

依使用者在 IWLS 多輪探索中的經驗，DeepSeek V4.1 Flash 執行力強，複雜推理較弱。可考慮用 Pi 啟動 Flash 子 agent，交辦有明確步驟的實作、批次實驗和測試。交代檔案範圍、輸入、預期產物和驗收指令。主 agent 或強推理模型負責架構選擇、困難除錯與最終驗收，整合前用測試或等價檢查複核。

續跑時依節省 token 的潛力優先處理以下項目。

1. 久置且上下文很長的子 agent 若重新載入成本高，優先開新 thread。交接目標、最佳結果、已試方向、產物路徑和驗證指令。
2. 依上一輪增益或新假設選擇要續跑的方向，避免每輪喚醒所有舊 agent。
3. 用腳本批次產生、驗證、評分和篩選候選，只回報改善與例外。
4. 每輪留下精簡摘要，供主 agent 在上下文過長時接續。限制工具輸出，合併重複的 issue 更新。

用[分執行緒用量](../../tools/llm/token-usage-by-agent.md)比較續跑首筆未快取輸入、整輪輸出與通過驗證的成果。
