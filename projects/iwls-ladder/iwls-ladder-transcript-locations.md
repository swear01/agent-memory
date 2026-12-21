---
title: IWLS ladder 舊對話紀錄位置
scope: projects/iwls-ladder
status: active
updated: 2026-12-22
tags: [IWLS, transcripts, codex, claude, pi]
---

要回顧第 6～15 輪的決策或 worker 過程時，原始對話都在主工作機上，不必重建：
- Codex 第 6～15 輪協調者：`~/.codex/archived_sessions/rollout-2026-12-15T14-05-59-01a2784e-*.jsonl`。它已封存，不在 `~/.codex/sessions/` 裡。
- 盲辨識（每題一個 Codex session）：`~/.codex/sessions/2026/12/12/`。
- Claude 各族群 worker（第 5～7 輪）：`~/.claude/projects/` 下名稱含 `aig-round6-iwls-ladder-run-seed{5,6,7}` 的目錄。第 6 輪的架構設計討論在名稱以 `aig-round6` 結尾的目錄。
- 目錄名以 `-` 開頭，shell 迴圈要用 `./*` 和 `du -sh --`。
- Pi／DeepSeek worker 與 LLM explorer：`~/.pi/agent/sessions/`。
