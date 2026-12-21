---
title: "部署器查詢 help 不應觸發部署"
scope: tools/cli
status: active
updated: 2026-12-22
---

# 部署器查詢 help 不應觸發部署

症狀：為核對部署器參數而執行腳本，腳本未處理 help，對任何參數照常部署。

有副作用的 CLI 要在開始修改前處理 help 與拒絕未知參數；用無副作用測試確認查詢參數不會改版本或產物。

子命令退役也要跑解析路徑。移除 `geminiCommand` 後，舊 `hapi gemini` 會由 `resolveCommand` 當成預設 Claude 啟動並把 `gemini` 當參數。應透過明確的退役錯誤或共用的 unknown-command 分支避免這種 fallback。
