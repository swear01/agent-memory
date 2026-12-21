---
title: PR 工作規則：獨立 PR、不疊 PR 與組合測試
scope: global
status: active
updated: 2026-12-22
---

- 每個 PR 都直接以最新的目標分支（例如 `upstream/main`）為 base，必須能單獨 review、單獨 merge。不要把 PR 疊在另一個未合併的 PR 上，也不要寫「只看最後一個 commit」。
- 多個 PR 需要同一個小型測試 seam 或 helper 時，在各自的 PR 裡放最小、簽名一致的版本，讓後合併的那個只產生 trivial conflict 或沒有 conflict，並在 PR 說明用一行註明。
- 例外只有使用者明確要求 stacked PR 的情況。

- 使用者要求任務分支推上去後自動跟進到合併：開正式 PR，依 `personal-pr-workflow` 在最新 head 觸發 bot review，修正後重新審查。確認審查和 CI 通過後合併至 main（或指定目標），驗證遠端結果。若有阻礙，明確回報，不能只推分支就結案。

## 組合測試前先確認 PR 已合併

- 在臨時 worktree 把一個或多個 PR 合併到 main 上做組合測試時，`git merge` 若失敗，後面的測試其實是在純 main 上跑，結果照樣全綠，看起來像通過。
- 另開的 session 建的 branch 可能還沒出現在 `origin/*`。這時 `git merge origin/<branch>` 會靜默失敗，指令串在 `&&` 之後或輸出被吞掉時尤其容易漏看。
- 做法：用 `git fetch origin pull/N/head:prN && git merge prN` 取 PR head。用 `git log -1` 確認出現 merge commit、新檔案確實存在，才採信測試結果。
