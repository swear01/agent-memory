---
title: "GitHub Actions 安裝 .NET 一直失敗（HTTP 409、不允許公開存取）"
scope: tools/github
status: active
updated: 2026-12-28
tags: [github-actions, dotnet, setup-dotnet, retry]
---

# GitHub Actions 安裝 .NET 一直失敗

- **症狀：** 與程式無關的 PR，CI 都在安裝 .NET 的步驟失敗。先是下載逾時，之後固定回 HTTP 409。同一個 workflow 約一小時前還能過。
- **原因：** 安裝程式最後改抓微軟的備用下載點，那裡直接回「不允許公開存取」。每隔幾分鐘自動重跑沒有用。
- **有效做法：** 另開一個只改 workflow 的 PR，改用 runner 內建的 .NET。先合併它，其他 PR 再併入最新的 main。