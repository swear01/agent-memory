---
title: GitHub required checks 只有 AND，要「任一審查通過」得自建彙總 check
scope: tools/github
status: active
updated: 2026-12-28
tags: [github, required-checks, ruleset, github-app, code-review]
---

# 要「任一審查通過」得自建彙總 check

required checks 必須全部通過，所以審查只要求一個由自己的 GitHub App 判定的彙總 check；一般 CI 仍各自列為 required。任一 provider 對目前 head 明確成功就通過，全部失敗才失敗，否則 pending。

實作時抓到的坑：

- 已 completed 的 Check Run 不要重開；狀態改變時建立新的 run。後續更新失敗時要把它結束，否則會留下永遠 pending 的 check。
- 同名 check 可能有多筆，依 ID 取最新，否則舊的 success 會蓋過新的 pending。
- ruleset 用 `integration_id` 把彙總 check 綁定到自己的 App，避免別的來源用同名 check 冒充。
- 有些審查 bot 只留言，沒有穩定的 success check。不要從留言文字猜通過。
- 實作這個 gate 的 PR 仍受舊的 required check 約束，舊 check 逾時時別的 provider 通過也解不開。

驗證範圍：測試與 CI 通過並已合併；沒有上線後的紀錄。

私人細節：用 `qmd.sh --private` 搜尋「any of required checks」。
