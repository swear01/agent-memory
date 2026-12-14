---
title: Grok Build（Cursor 登入）TUI /usage 不顯示訂閱額度
scope: tools/grok-build usage quota display
status: verified
updated: 2026-12-14
---

用 Cursor 訂閱登入 Grok Build（`~/.grok/auth.json` 只有 `cursor::session`、`oidc_issuer: https://cursor.com`）時，TUI 內 `/usage` 的 **Usage limit** 分頁只印 `Usage limits are managed by your team.`，看不到訂閱剩餘額度；但同一顆 binary 從 shell 跑 `grok usage --json` 拿得到 Cursor 方案額度。

- 驗證（2026-12-14，`grok` 2.0.21 / public 1.0.112，`[cli] channel = unified`，`grok update --check --json` 說已是最新）：`grok usage --json` → `{"plan":"Pro","period":"monthly","usedPercent":54.17,"resetsAt":"2027-01-02T05:31:58Z"}`。TUI 用 pty 重現，welcome 與 resumed session 都一樣只顯示 team-managed 那句。
- 動作：查額度用 `grok usage`（人看）或 `grok usage --json`；剩餘 = 100 − `usedPercent`。TUI `/usage` 在這個登入型態下不可信，換版本前先重驗。
- 旁證：同帳號 `grok sessions list` 會警告 `cloud sessions: Your auth token is invalid or expired`（Cursor 換來的 token 只給 chat proxy 用），與額度顯示無關。
- 上游沒有公開 issue tracker（binary 閉源，只有 `xai-org/plugin-marketplace`）；要確認修沒修只能換 channel 或版本重測。
