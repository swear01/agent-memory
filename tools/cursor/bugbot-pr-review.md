---
title: Cursor Bugbot 回 Skipping Bugbot disabled，但 dashboard 顯示已啟用；usage limit 留言
scope: tools/cursor
status: active
updated: 2026-12-28
---

- **`Skipping Bugbot: Bugbot is disabled for this repository`，但 dashboard 顯示已啟用。** 關掉再打開 repo 開關、幾分鐘後重新觸發仍得到同一句，沒有找到解法。這是服務不可用，不是審查結果；不要對同一個 head 一直重觸發，改用另一個 provider。
- `Bugbot couldn't run - usage limit reached` 每次 push 都出現：帳號層級的 Trigger Mode 是 `Every Push`，改成 `Manual Only`，需要時用 `bugbot run`。改完重新載入設定頁確認已保存。合併前仍要驗證最新 head 有完成且通過的 review。

私人細節：私人庫 `profile/pr-review-preferences.md`
