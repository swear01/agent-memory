---
title: Review provider 卡住時直接換下一個，不要一直等
scope: global/workflows
status: active
updated: 2026-11-30
---

觸發 PR review 後，若第一順位的 provider（Swear Review）卡在 queue、遲遲沒有回應，直接換 Claude（`gh pr comment N --body '@claude review this PR'`），不要一直等。這是使用者的明確指示，適用所有 repo。

Claude 的最終留言要寫明審查的是最新 head（例如「current head 7aeffa1」），而且結論是「LGTM」或「nothing blocking」，才算通過；只寫 finished 不算。2026-11-30 在 swear01/game_per_week #43–#47 實測，每次 15–45 秒就有結果。
