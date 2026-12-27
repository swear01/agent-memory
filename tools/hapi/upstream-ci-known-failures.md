---
title: tiann/hapi 的 CI 紅燈：已知的偶發與既有失敗，怎麼判定不是自己造成的
scope: tools/hapi
status: active
updated: 2026-12-28
tags: [hapi, ci, flaky, github-actions, android, ios, wrapper-parity]
---

# tiann/hapi 的 CI 紅燈

## 先判定

- 核對測例名稱、行號和斷言，對得上才當成既有問題。
- **自己的多個 PR 失敗在同一組測例、main 是綠的，就先當成自己造成的。** `wrapper-parity` 曾被判成偶發，其實是新加的 metadata 欄位改變了 golden 檔，見 [wrapper parity 快照](wrapper-parity-goldens.md)。
- `app-build` 和 `test` 是彙總 job，跟著別的 job 紅，不要另外查。
- 外部貢獻者不能重跑上游 CI。確定是偶發時推一個空 commit 跑新一輪；上游用 squash merge，main 不會多一筆紀錄。

## 上游自己的 commit 或不相關的 PR 上也出現過

- iOS：`ComposerMentionPresentationTests` 第 133 行（`isFirstResponder`，[紀錄](https://github.com/tiann/hapi/actions/runs/44251334925/job/134623052864)）、`TranscriptRefreshTests` 與 `TranscriptTypographyTests` 的案例（[紀錄](https://github.com/tiann/hapi/actions/runs/46139078765/job/140962855144)）、`CodexPlanActionPresentationTests` 第 167 行、`SessionSplitPresentationTests` 第 170 行 `iPad navigation/layout did not settle`。
- iOS：`SBMainWorkspace` 啟動失敗，見 [模擬器計時](../xcode/github-hosted-simulator-timing.md)。
- `mac-catalyst`：測試都通過，只有上傳結果到 Azure Blob 時 `getaddrinfo ENOTFOUND`。
- Android：`HubEndpointRouterTest` 的 callTimeout 計時、`transcript-layout (36)` 模擬器。
- Android：`QuestionDetailsTest` 等 JSON 逾時，修正在 [#2927](https://github.com/tiann/hapi/pull/2927)（2026-12-13 未合併）。
- Android `build`：多個測試類別在初始化時失敗，錯誤是 Robolectric 的 `MavenArtifactFetcher` → `IOException`。這是下載 android-all jar 失敗，測試本體還沒執行。
- Android API 29：`HomeScreenTest.backDismissesKeyboardBeforeSearchAndImeSearchKeepsTheQuery` 預期 `[Build]`。
- `wrapper-parity`：Claude `interrupt` 少一筆 `initialize`；`plain-turn` 在 `session-end` 後少一個 `ping`。
- `browser`：分享圖片預覽的縮放測試（`share-turn.spec.ts`）。

## 本機測試的既有失敗

- Hub 的 `passkey.bundle.test.ts` 兩項：本機 Bun 1.3.14 與 repo 指定的版本不同，見 [測試隔離](parallel-test-tmpdir.md)。
- Hub 的 `throttles ready notifications`：冷卻窗只有 20 ms，未修改的 upstream 也失敗過。
- 新 worktree 跑 CLI 測試固定失敗 12 個：`rg` 和 `difft` 執行檔還沒解壓，CI 不受影響。
- 主機負載高時，CLI 的 vitest 會在啟動測試 Hub 時逾時（`Hub did not become ready within…`），所有案例都沒跑到。只跑定向測試加 typecheck，全套交給 CI。

私人細節：用 `qmd.sh --private` 搜尋「HAPI PR 的審查」。
