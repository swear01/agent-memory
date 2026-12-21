---
title: AIG PR 的 review 判定：Claude workflow 與 Gemini 留言
scope: projects/aig-gpu
status: active
updated: 2026-12-22
tags: [AIG, PR, review, claude, gemini]
---

- Gemini 只會留下 COMMENTED 評論，不會給出通過或不通過的最終判定，不能當作合併的通過依據。
- 合併依據用 Claude workflow。留言內容要**單獨一行** `@claude review`。寫成 `@claude review this PR` 只會被 bot 回覆用法提示，不會開始 review。
- 結果是 github-actions 的留言，格式為 `Claude review PASS|FINDINGS for commit <sha>`。
