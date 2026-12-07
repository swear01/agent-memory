---
title: GitHub PR review 與 CI 診斷的證據邊界
scope: tools/github
status: verified
updated: 2026-12-07
---

Swear CheckRun SUCCESS 不一定代表檔案被審查。CPAchecker PR214 的 Markdown-only
變更明確顯示 `Review skipped: no items were selected`；0 findings 是 scope-skipped，
不能稱為實質文件 review。另有 exact-head Gemini 明確無待修意見，才作為該 PR 的
外部審查通過證據；其文件 diff/link/status 驗證另外記錄。

依使用者既定 OR 規則，current-head 的一個 clean provider 足夠。PR211 的
Swear 是 infrastructure/model failure，main 無 protection、rulesets 或 required
checks；GitHub 整體顯示 UNSTABLE 僅來自非必要 provider check。核對最新 head、
MERGEABLE、全部實際 required checks 和 Gemini 的 exact-head clean response 後，
使用普通 `gh pr merge --match-head-commit`，不用 admin，也不改 repository gates。
不能把 optional provider failure 改寫成 CI 全綠。

同一帳號在不同 HAPI session 的 GitHub API capabilities 可能不同。PR214 worker
可 push branch 卻收到 CreatePullRequest permission failure；integration session
以既有授權建立相同 branch 的 ready PR 成功。這證明當次操作權限不同，不證明
GitHub 帳號整體失去權限。可由已授權的 integration session 接手具體 PR 操作，
不用移交 token、修改全域 credentials 或重新向使用者要求已給過的同意。


GitHub review inline comment 的 `commit_id` 可隨新 head 重新定位，不能單靠它判定
finding 屬於最新 review。PR213 的舊 b81 finding 後來顯示 current c27 commit_id；
`original_commit_id` 和 `pull_request_review_id` 仍指向原始審查。核對 review 本身的
head、provider terminal response 與舊 finding 修正狀態。Codex summary 的 Completed
也不等於 clean；有明確「Didn't find any major issues」和相符 reviewed commit 才接受，
不能在它仍帶 findings 時以完成狀態當通過。

`gh run rerun` 回覆 `job ... cannot be rerun` 只證明該次 CLI 重跑操作失敗，
不能單憑此訊息就斷言是權限不足。應分開核對 gh 版本與錯誤來源、workflow/job
狀態、實際 API 回應及官方權限要求。repository API 的 `permissions.push=false`
是當下 repository 權限證據，不等於已證明上述 CLI 錯誤的直接原因；能更新 fork
branch 也不代表具備上游 Actions 管理權限。未完成因果核對時，明確標為待查。

HAPI PR1771 的 iOS `concurrentSyncTailCallsCoalesceIntoASingleRun` 曾在
`MessageWindowControllerTests.swift:106` 回報 requests.count 預期 1、實際 2。
可確認該次失敗、該檔未被本次修正改動、前一 head 的 package suite 通過；
這些證據仍不足以把「確定是偶發測試」或「與變更完全無關」寫成根因結論。
應另核對測試同步方式、Swift 排程契約與可重現結果。此案例的排程根因與
重跑失敗原因尚未完成調查，不將推測保存成已驗證事實。

Swear Review 可能回報 finding 卻不公開內容（Verto PR #12，2026-10-22）：CheckRun
`success`、摘要 `Review completed with 1 finding(s); gate mode is off`，PR 摘要留言
寫 `1 findings total / 0 inline comments`，check-run text 與 annotations 也只有
`bug: 1`。看不到內容就無法驗證或修正，不能當成乾淨通過；照 OR 流程改請下一個
provider（該 repo 已裝 Claude Code Action，`@claude review this PR` 約 20 秒回覆並
明確寫出 verdict）。

已觸發的 review 還在跑時不要合併，即使另一個 provider 的意見都已判定不成立。
swear01/kAIhoot PR #1：子 session 婉拒 Gemini 對最新 head 的意見後就合併，Swear Review
incremental 的結果在合併後 36 秒才貼出，其中一項是可重現的 bug（含 `-` 選項的排序題
不作答），只好再開 PR #2 補修。被婉拒的意見不算 terminal pass；等不到結果就停下來回報。
判斷「還沒回來」前先查該 head 的 check-run：Swear Review 0 findings 時不會產生 PR review
物件，只有 check-run `Swear Review`（summary 為 `Review completed with 0 finding(s)`）和
一則 issue comment，用 `gh api repos/<owner>/<repo>/commits/<sha>/check-runs` 核對完成時間
早於合併時間。交辦給子 session 時把這條寫進 brief。
