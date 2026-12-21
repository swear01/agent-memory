---
title: "先在乾淨上游確認缺陷再提出修正"
scope: tools/git
status: active
updated: 2026-12-21
---

# 先在乾淨上游確認缺陷再提出修正

## Problem

使用者指出，工作樹版本表現良好並不證明上游需要修復；歷史記錄另指出，本地捲動卡頓混入了前一個 session 留下的未提交 guard。

## Durable rule

以獨立、乾淨且版本明確的上游工作樹對照重現，分開記錄上游缺陷與本地未提交修改造成的行為。保留既有髒工作樹，不為了取得乾淨基線而丟棄他人修改。

## Boundary

適用於共享 checkout 或多個 agent 曾修改的專案。

## Verification

未重新執行歷史測試，不把助手陳述或修復計畫當成已驗證的結果。
