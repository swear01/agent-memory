---
title: GitHub PR review 與 CI 診斷的證據邊界
scope: tools/github
status: active
updated: 2026-12-22
---

判定 PR 能否合併或 review 是否完成前，先分清證據來源。每一節以一個症狀開頭。

## Swear CheckRun SUCCESS 不一定代表檔案被審查

- 看到 `Review skipped: no items were selected`（例如 Markdown-only 變更）時，0 findings 是 scope-skipped，不能稱為實質文件 review。
- 只有 exact-head Gemini 明確表示無待修意見，才作為該 PR 的外部審查通過證據。文件的 diff、link、status 驗證另外記錄。

## 合併的 OR 規則

- 依使用者既定 OR 規則，current-head 的一個 clean provider 即足夠。
- 若 Swear 失敗屬於 infrastructure/model failure，且 main 無 protection、rulesets 或 required checks，GitHub 整體可能顯示 UNSTABLE。這只來自非必要 provider check。
- 核對最新 head、MERGEABLE、全部實際 required checks，以及 Gemini 的 exact-head clean response 後，用普通 `gh pr merge --match-head-commit`。不用 admin，也不改 repository gates。
- 不能把 optional provider failure 改寫成 CI 全綠。

## Provider 完全沒有審查輸出時，先確認 repo 已連結 Gemini

- 症狀：Gemini Code Assist 對某 repo 從未給出審查。原因是 repo 未連結（Developer Connect link 缺失），GitHub app 本身正常。
- 執行 `gemini-link OWNER/REPO`（例如 `gemini-link swear01/Verto`，輸出 `linked`），不需要瀏覽器步驟。
- 連結後在 PR 上執行 `/gemini review`。已合併的 PR 也能取得審查。

## 同一帳號的 GitHub 權限可能因 session 而異

- 同一帳號在不同 HAPI session 的 GitHub API 能力可能不同。例如一個 worker 能 push branch，卻收到 CreatePullRequest permission failure；另一個已授權的 integration session 能為相同 branch 建立 ready PR。
- 這代表當次操作的權限不同，不代表帳號整體失去權限。
- 可由已授權的 integration session 接手具體 PR 操作。不要移交 token、修改全域 credentials，也不要重新向使用者要求已給過的同意。

## 已觸發的 review 還在跑時不要合併

- 即使其他 provider 的意見都已判定不成立，也要等已觸發的 review 完成才合併。被婉拒的意見不算 terminal pass。
- 曾在 Gemini 意見被婉拒後就合併，之後 Swear Review incremental 才貼出結果，其中一項是可重現的 bug，只好另開 PR 補修。
- 等不到結果就停下來回報。
- 判斷「還沒回來」前，用 `gh api repos/<owner>/<repo>/commits/<sha>/check-runs` 查該 head 的 check-run。Swear Review 0 findings 時不會產生 PR review 物件，只有 check-run `Swear Review`（summary 為 `Review completed with 0 finding(s)`）和一則 issue comment。check-run 完成時間早於合併時間，才可視為已完成。
- 交辦給子 session 時，把這條寫進 brief。

## Review 內容不可見時不能當乾淨通過

- Swear Review 可能回報 finding 卻不公開內容：CheckRun `success`，摘要 `Review completed with 1 finding(s); gate mode is off`，PR 摘要留言寫 `1 findings total / 0 inline comments`，check-run text 與 annotations 只有 `bug: 1`。
- 看不到內容就無法驗證或修正，不能當成乾淨通過。改請下一個 provider：該 repo 已裝 Claude Code Action 時，`@claude review this PR` 約 20 秒回覆，並明確寫出 verdict。

## Inline comment 與 review 的 head 判定

- GitHub inline comment 的 `commit_id` 可隨新 head 重新定位，不能單靠它判定 finding 屬於最新 review。`original_commit_id` 與 `pull_request_review_id` 仍指向原始審查。
- 核對 review 本身的 head、provider terminal response，以及舊 finding 的修正狀態。
- Codex summary 的 Completed 不等於 clean。只有明確寫「Didn't find any major issues」且 reviewed commit 相符，才接受為通過；仍帶 findings 時不能以完成狀態當通過。

## `gh run rerun` 失敗的原因要分開查

- `job ... cannot be rerun` 只證明該次 CLI 重跑操作失敗，不能單憑此訊息斷言是權限不足。
- 分開核對：gh 版本與錯誤來源、workflow/job 狀態、實際 API 回應，以及官方權限要求。
- repository API 的 `permissions.push=false` 是當下 repository 權限證據，但不等於已證明 CLI 錯誤的直接原因。能更新 fork branch，也不代表具備上游 Actions 管理權限。
- 未完成因果核對時，明確標為待查。
