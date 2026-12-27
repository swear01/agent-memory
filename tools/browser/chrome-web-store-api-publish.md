---
title: "用 Chrome Web Store API V2 自動發布擴充功能：成員待接受仍 403、上傳成功卻判失敗、job 被略過仍是綠燈"
scope: tools/browser
status: active
updated: 2026-12-28
tags: [chrome-web-store, service-account, github-actions, release]
---

# Chrome Web Store API V2 自動發布

- **403 `PERMISSION_DENIED`，token 和 publisher ID 都正確。** 服務帳號要在 Developer Dashboard → Account 加為成員（角色 Item manager），狀態停在「待接受」時仍回 403。這一步沒有 API。
- **上傳其實成功，script 卻判失敗。** V2 的狀態是 `SUCCEEDED`，不是 `UPLOADED`。先印出真實回應再寫判斷式。`itemError` 有內容才算失敗，空陣列不算。
- release 成功但商店沒更新時，先看該次 run 有沒有 store job。被 `if: vars.X == 'true'` 擋掉的 job，整個 run 仍是綠的。

workflow 寫法見 [tag 發布 workflow](../github/tag-release-workflow-pitfalls.md)。

私人細節：用 `qmd.sh --private` 搜尋「chrome web store api publish」。
