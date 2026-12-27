---
title: "用 tag 發版的 GitHub Actions：重跑後檔案和 checksum 對不上，與 secrets 條件"
scope: tools/github
status: active
updated: 2026-12-28
tags: [github-actions, release, tag, secrets, checksum]
---

# 用 tag 發版的 GitHub Actions

- **重跑時檔案和 checksum 對不上。** 重新建置會得到不同的位元組。draft 要整組換掉；已發布的 release 則下載原檔，驗過 `SHA256SUMS` 再往下傳。
- **`if:` 裡不能用 `secrets`。** 用 `vars.X_ENABLED` 之類的非敏感變數當開關，secret 只放進需要的 step。開關開著卻缺 secret 時要失敗，不要靜默跳過。

重跑舊 tag run 不會用到新 workflow，見 [Actions 不啟動](actions-not-starting.md)。
