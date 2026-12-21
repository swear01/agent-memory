---
title: PR 一律獨立，不疊 PR
scope: global
status: active
updated: 2026-12-21
---

- 每個 PR 都直接以最新的目標分支（例如 `upstream/main`）為 base，必須能單獨 review、單獨 merge。不要把 PR 疊在另一個未合併的 PR 上，也不要寫「只看最後一個 commit」。
- 多個 PR 需要同一個小型測試 seam 或 helper 時，在各自的 PR 裡放最小、簽名一致的版本，讓後合併的那個只產生 trivial conflict 或沒有 conflict，並在 PR 說明用一行註明。
- 例外只有使用者明確要求 stacked PR 的情況。
- 來源：2026-12-07 tiann/hapi#2816 被疊在 #2813 上，使用者明確糾正「不要亂疊」。

- 2026-12-12 使用者要求任務分支推上去後自動跟進到合併。開正式 PR，依 `personal-pr-workflow` 在最新 head 觸發 bot review，修正後重新審查。確認審查和 CI 通過後合併至 main（或指定目標），驗證遠端結果。若有阻礙，明確回報，不能只推分支就結案。
