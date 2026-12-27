---
title: 公開 repo 掛 self-hosted runner：在 runner 端擋 fork PR，與 GPU 測試略過卻是綠燈
scope: tools/github
status: active
updated: 2026-12-28
tags: [github-actions, self-hosted-runner, fork, security, gpu]
---

# 公開 repo 掛 self-hosted runner

- workflow 裡的 fork 條件會被 fork PR 改掉。除了把核准政策設為所有外部貢獻者都要核准，在 runner 端再加 job 開始前的檢查，拒絕來自 fork 的 PR；這段不在 PR 改得到的檔案裡。
- 服務若指向臨時 worktree 裡的啟動腳本，刪掉 worktree 後，下次重啟就找不到。合併後改指到主要 checkout，重啟並確認 runner 上線。
- GPU 測試在沒有可用 GPU 時會回報「略過」，CI 仍是綠的。要另外檢查 GPU 測試真的有執行。

持久 runner 的設定見 [Docker runner](self-hosted-runner-in-docker.md)。
