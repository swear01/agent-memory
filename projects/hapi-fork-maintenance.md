---
title: HAPI 維護版的授權邊界與出版前檢查
scope: projects/hapi-fork-maintenance
project: hapi
status: active
confidence: high
created: 2026-08-18
updated: 2026-12-22
tags: [hapi, fork, upstream, release, rollout]
---

# 維護版的授權邊界與出版前檢查

相關細節分開記在：[release、carry 與 rehearsal](hapi-fork-release-carry-and-rehearsal.md)、[fork 審查與 CI](hapi-fork-review-and-ci.md)、[機群交接與 rollback](hapi-fleet-rollout-and-rollback.md)、[UI 與 runtime 陷阱](hapi-ui-and-runtime-pitfalls.md)。

## 授權範圍

- 更新既有 `tiann/hapi` PR 的授權只涵蓋該 PR 的 head 分支。
- 搜尋、重現、開 issue、實作和發 PR 各自有範圍。
- 合併、auto-merge、關閉 PR、改 fork main、發版和部署，各自需要明確授權。
- 綠燈和 `MERGEABLE` 只代表可交給維護者，不代表可以合併。

## 先確認上游是否已納入

- 先查 upstream main、既有 PR 與實際維護版 tree。
- 功能可能已被後繼 PR 或 squash 納入，即使原 PR 仍顯示 OPEN。
- 維護版的 overlay bug 優先修造成它的 PR 或 fork overlay，不要對 upstream main 開 issue，因為那裡不存在該 bug。

## 向別人的 feature branch 補修

- 向別人的 feature branch 提交補修，不會更新原 upstream PR。
- 從該 feature 的實際 head 建 publication branch，並測它的 exact tree，避免夾帶驗證用的 upstream merge。

## 更新自己的 upstream PR

- 先比對 PR head 與遠端 branch SHA。
- 用新的 upstream worktree merge 既有 head，保留 ancestor 後 fast-forward push。既有使用者 worktree 不 reset。
- 若 `base.ref=main` 仍 checkout 到舊 trusted workflow，要檢查 `base.sha`。
- 對同一 PR PATCH `{"base":"main"}` 會刷新 base SHA，但不改 head。需要新的 review 時，提交具體維護說明觸發 `edited`，或由有權限的 maintainer rerun。

## 把修正帶進 fork main 之前

- 先確認沒有別的 session 正在出版。`origin/main` 的 `cli/package.json` 版本比最新四段式 tag 新，或有開著的 release／`Review only` PR，就代表有人出到一半。
- 用 `list_peers`、`inspect_peer` 找到擁有者，把 carry 交給它。自己不推 main、tag，也不推該 PR 的 head。head 一動，對方的 rehearsal 會報 `PR_AUDIT_HEAD_STALE`。
- `audit-release.sh` 需要 main 上有可達的四段式 tag。未打 tag 的 main 不能再加 carry 重產同一版紀錄，應改出下一個四段式版本，讓機群只升級一次。
