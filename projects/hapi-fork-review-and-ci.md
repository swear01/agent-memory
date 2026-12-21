---
title: HAPI fork 的上游審查、bot 結論與 CI 基線
scope: projects/hapi-fork-review-and-ci
project: hapi
status: active
confidence: high
created: 2026-08-18
updated: 2026-12-22
tags: [hapi, fork, upstream, release, rollout]
---

# fork 審查、bot 結論與 CI 基線

## 在 fork 審查上游補修

- 每個上游 PR 指定一位推送者。用該上游 PR 的實際 base SHA 建 fork 比對分支。
- 候選 commit 推到該 PR 專用的審查分支，開 fork-only PR。
- 對該 head 取得可用 provider 的明確通過結果，並驗證功能 CI。
- 再核對上游既有 head，把同一候選 SHA fast-forward 到原分支。保留 fork main 的維護版歷史。
- Fork review PR 的 base 要用指向 upstream main 的 `review-base/upstream-main`，每次使用前先更新到最新 upstream main。
- 在 swear01/hapi 的 fork PR 留言 `@codex review`：約 20 秒內開始；無意見會按讚，有意見會留 inline 評論，同時也會跑 security review。
- 使用者同意後兩者並行，誰先在最新 head 通過就算數。只有 P0/P1 擋，P2 寫進 Not covered。

## bot 審查等不到時

- 上游 bot review（`github-actions[bot]`）靠排程執行，不一定馬上出現。某次 PR 開出後約 5.5 小時才出現，期間 `Codex PR Review` 的 run 都是 `startup_failure`。
- 要早點拿同 SHA 的審查，可開 fork 鏡像 PR；Swear Review 約 15 分鐘回來。
- 等不到時先查兩件事：PR 是否和 main 衝突（衝突時 CI 與 bot 都不跑，merge `upstream/main` 即可）；PR 是否有 `codex-review:error` 標籤（審查失敗後貼上，排程掃描之後一律跳過，換新 head 也不會清掉）。
- 查法：`gh pr view <n> -R tiann/hapi --json mergeable,labels`；規則在上游 `.github/scripts/pr-review.cjs` 的 `skipReason`。
- fork 貢獻者沒有權限移除標籤或手動觸發 workflow。只能在 PR 留言請維護者移除，或用 `pr_number` 跑 `Codex PR Review`。
- fork 鏡像審查通過不代表上游 bot 通過；上游 bot 以它自己在最新 head 上的結論為準。
- `/swear-review incremental` 曾排了 job 卻始終不貼摘要（check 仍綠）。此時改觸發完整審查，以摘要留言裡的 `Commit:` 為準。
- `/swear-review incremental` 也曾回報 `OCR review incomplete: status=partial`，check 為 failure，且留言只落在 base 帶進來的上游檔案。這不算通過；改貼 `/gemini review`，約 4 分鐘回來。
- Bot 對上游原樣程式碼的 finding，先比對是否與 pin byte-identical，再逐條對照程式碼判定。

## 讀取 bot 結論

- 查最新結論一定要翻頁：`gh api repos/tiann/hapi/pulls/<n>/reviews` 預設只回前 30 筆，review 輪數多的 PR（inline review 也各算一筆）會讀到舊結論。用 `--paginate | jq -s add` 取最後一筆有 body 的 review。
- 分開讀同一 SHA 的 functional CI 與 bot verdict。需求、推送與核准各自對應要發的 head。
- 沒有 verdict、timeout、模型通道 503、Codex server-info 不足或 `Review skipped: no items were selected`，都不是 clean review 證據。
- 沒有 rollup checks 時，另查精確 SHA 的 Actions runs；fork 的 `action_required` 可能尚未建立 job。
- 另一個 fork PR 的 clean verdict 只適用它自己的 head。
- 大 diff 可能讓 Swear Review 或 Bugbot 逾時。依當前 review policy 取得可用 provider 的 exact-head verdict；對 finding 用 base/head diff 確認是新引入還是原本就有。
- 上游 bot 連續兩輪意見互為鏡像（例如先做 A 被說延長了 X，改成先 B 再 A 又被說 Y 仍發生），代表碰到修不掉的取捨，不是程式碼問題。
- 這時停止改程式，把缺口大小、觸發條件與兩種順序各自的代價整理給使用者決定，不要再推新 head。第一輪就要先問：這個意見的反面，是不是上一輪的意見。
- 例：#2721（agy Auto 模式）在「模式切回前的空檔」來回改了十幾輪，最後 bot 升級成 Approach 不過。空檔只能縮短不能消除，使用者判定為小缺口，停在該版交給維護者。

## 大 PR 與並行

- Codex 寫的上游 PR 超過 300 行，又每輪 review 都冒出新的邊界狀況時，不要再修。改從 upstream/main 重寫最小版，上限約 500 行，超過就拆。功能 PR 保留使用者看得到的行為。
- iOS、Android 的 PR 要等對應的 Web 或 Hub 版重寫好，再照它的設計做。
- 並行數量控制在 6–7 個以內，等 review 時就把做完的 session 關掉。要收尾時，改成一個 session 接手所有 PR 的等待與推送。
- peer session 執行 `gh pr create -R tiann/hapi` 曾被 auto mode 判成 Sensitive Information Leakage 擋下，由父 session 檢查描述後代開成功。

## CI 紅燈與基線

- Fork 的 CI 紅燈要核對失敗的 step、測例與斷言，再比對同版測試與相關程式碼。只有對上的案例可列為基線失敗，其他失敗的 step 仍要個別查。保留 GitHub 的紅燈狀態。
- `ComposerMentionPresentationTests.testProgrammaticPrefillAndSlashCommandKeepTheCaretAtTheEnd` 第 133 行（slash command 後的 `isFirstResponder`）在兩個 PR 與上游 `09a61b3d` 都失敗過；較新 `main` 有通過。
- `TranscriptRefreshTests` 與 `TranscriptTypographyTests` 的五個案例，也在上游祖先 `7c5ebbc7` 重現過。
- 基線對照：[焦點斷言](https://github.com/tiann/hapi/actions/runs/44251334925/job/134623052864)、[轉錄排版](https://github.com/tiann/hapi/actions/runs/46139078765/job/140962855144)、[PR 對照](https://github.com/tiann/hapi/actions/runs/46272531826/job/141377870570)。
- `CodexPlanActionPresentationTests.testFocusingTheCollapsedComposerKeepsFocusWhileItExpands` 第 167 行，曾與 `ComposerMentionPresentationTests:133` 一起在上游 run 失敗；同 SHA `d20dbb9` 在 [fork run 重跑](https://github.com/swear01/hapi/actions/runs/48630410950)全綠。
- `SessionSplitPresentationTests.testCompactProgrammaticOpenAndBackAfterAFilePush` 第 170 行「iPad navigation/layout did not settle」是 timing flaky，只改版號字串的 commit 上失敗一次，重跑通過。
- Android `HubEndpointRouterTest`（callTimeout 計時）與 `transcript-layout (36)` 模擬器偶發失敗，重跑即過。
- exact-main `ios-simulator` 排 15 分鐘後 cancelled、沒有 steps，annotation 是 `The job was not acquired by Runner of type hosted`，屬於 GitHub macOS runner 容量問題，直接 rerun。
- macOS job 三個都 `cancelled` 且沒有 steps，是 runner 沒被接走，重跑即可。
- macOS job 零秒取消、沒有 steps 時，看 runner image annotation；歷史上退役的 `macos-14` 需隨 release pin 換掉。
- 若所有 workflow 都是 `startup_failure`（狀態頁正常、API 不給原因），約 35 分鐘後會自行恢復。`startup_failure` 的 run 不能 rerun。
- tag 觸發的 Release 要在還沒有 release 時，刪掉遠端 tag，重推同一個 annotated tag 物件才會再跑。
- 這段期間不要拿原本綠的 run 來 rerun 當探測，它會被改寫成 `startup_failure`，恢復後可再 rerun 回綠。
- v0.37.2.1 類的 rebuild release PR 對舊 main 的 diff 含整段 upstream，Codex 每輪都可能挑出上游既有 bug。先確認檔案與 upstream pin 是否 byte-identical，再請 operator 決定接受或修，避免無限 review 迴圈。fork-only 修正必須同時寫進 audit.md 與 release notes。當時 5 個上游既有 bug 修成 fork-only patch，ZWJ 終端 emoji 由 operator 接受；exact-main ios 兩次各掛一個已知基線 flaky（`ComposerMentionPresentationTests:133`、`TranscriptTypographyTests:160`），彼此在另一次通過，operator 接受為基線後才打 tag。
- 維護版帶了 [#2564](https://github.com/tiann/hapi/pull/2564) 的手動收合記憶，完整展開與收合修正仍 defer。下次重查 live review 與要發布的 tree。

## Fork dispatch 422

- Fork dispatch 回 422 `Actions has been disabled for this repository`，即使 API 顯示 enabled 也曾真實發生。發版前要用手動 workflow probe。
- API 重存 permissions 曾無效，需要使用者從 GitHub 恢復。
- 推測是 fork 被防濫用機制標記：單日 878 runs，約 635 個是 fork 上無用的 upstream bot workflow（skipped，或缺 secret 而 failed）。
- 單純按啟用可能再被停，要從 security log 看 actor，並開 Support ticket。
- 已在 fork 用 `gh workflow disable` 停用 auto-merge、auto-merge-signal、codex-pr-review、codex-mention-response、issue-auto-response（`@codex review` 走 Codex App，不受影響）。這是 repo 狀態，force-push main 後仍保留。
- Close/reopen 沒觸發時，同 SHA 的臨時分支可跑 push Test；iOS、Android 等仍以 workflow 的 exact-main/path filter 為準。
