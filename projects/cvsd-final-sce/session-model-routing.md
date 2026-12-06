---
title: CVSD SCE MAIN 執行與諮詢的常態模型
scope: projects/cvsd-final-sce
status: verified
updated: 2026-12-06
---

CVSD SCE 的 MAIN 新開常態執行 session 使用 Claude Opus 5.5。獨立詢問、覆核與顧問 session 使用 Claude Fable 5.2，沿用 fresh session 與 `extra` 名稱前綴。這是 2026-11-30 使用者指定的專案常態。既有票保留原 owner、工作和證據，於結案或安全交接時按新規則補位。

HAPI 派工時明確指定 Claude Code 與該型號，讀回執行端確認型號和任務確實已接手。若型號無法選取、認證失效，或執行環境有阻擋，在 MAIN 帳本記下實際原因與影響的票。REPORT／Talk 仍負責被動查證與轉達。

使用者另說明（2026-11-30）：不要為額度節制派工，沒撞到上限就照常開；真撞到上限時，才在帳本記下實際錯誤和受影響的票。CVSD 是流水線設計，現有候選在跑合成或 APR 時，要平行開下一個候選的 RTL 線。下一候選的方向與疑問交給 `extra` 開頭的 Fable 5.2 顧問 session。

使用者補充（2026-11-30，經 REPORT）：顧問除了 Fable 5.2，也可以開 Codex 的 GPT-6.2（`extra` 開頭、fresh；MAIN 用 `gpt-6.2-sol`，即 config 預設，permissionMode autoReview）。同一題可以 Fable 與 GPT-6.2 各問一次，彼此不看對方的報告，再由 MAIN 交叉比對。

使用者更新（2026-12-06，經 REPORT）：「现在要开始暂时尽量少用 Codex，因为我的额度已经用光了」。在使用者說額度恢復前：
- 不新開 Codex/Astra/Sol session，執行者和顧問一律用 Claude。
- 原本的 Codex 執行者 SCE392 已歸檔，工作由 Claude 執行者 SCE380 接手。
- 這條取代 12/04「優先用 GPT」的做法。
