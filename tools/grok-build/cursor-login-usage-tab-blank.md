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
- 上游狀態（2026-12-14 查）：`xai-org/grok-build` 是 Apache-2.0 公開原始碼，但 `has_issues: false`、快照停在 2026-09（`SOURCE_REV 559751f`），`crates/codegen/xai-grok-login/src` 還沒有 `cursor/` 模組，所以公開原始碼裡完全沒有 Cursor 登入與 Cursor 額度路徑。公開版 `usage_modal.rs:763` 就是 `!usage_visible → "Usage limits are managed by your team."`，只認 xAI 消費者 billing（`CreditBalance`）。`grok --debug` 開 `/usage` 完全沒有 billing 請求，只有 `GetTeamAdminSettingsOrEmptyIfNotInTeam`，證明這個 build 把 Cursor 登入當非消費者 billing 帳號。
- 回報管道（2026-12-14 查）：GitHub 不行（`has_issues/has_discussions/has_wiki` 全 false，CONTRIBUTING 明說不接受外部 PR/issue，SECURITY 只收漏洞到 HackerOne `hackerone.com/x`）。官方文件 https://grok.com/help/troubleshooting/reporting-bugs 指定「Post on forum.cursor.com」+ Request ID（Chat 的 ⋯ 選單）；`/feedback <msg>` 直送團隊（官方 launch post 說這是回報 bug 最快路徑，`features.feedback` 預設 true，失敗會存 Drafts）。論壇 Bug Reports 分類 `forum.cursor.com/c/support/bug-report/6` 有官方人員回覆。
- 2026-12-14 已用 `/feedback` 送出回報（TUI pty 驅動，同一 `cursor::session` 登入）：畫面出現 `Sending feedback` → `Thanks for the feedback! The Grok Build team is on it.`，`--debug` 檔有 `worker::feedback: feedback sent session_id=…`，代表確實送出（不是存 Draft）。內容要點：`/usage` 只顯示 team-managed、`_x.ai/auth/info` 的 team 欄位全 null、`grok usage --json` 有值、debug 裡沒 billing 請求。後續若要提高可見度，得使用本人 forum 帳號在 `forum.cursor.com` Bug Reports 開帖（需登入，agent 無法代登）。
- 官方表態（2026-12）：Colin 於 forum 180445（2026-12-11）承認行動版「Grok Build app: there's no usage screen in the current version yet… The team is working on adding one」；桌面版有 `Settings → Agents → Usage Summary → Always` 的使用量圈。forum 179623（2026-11-30）宣告 Cursor 並入 Grok Build，TUI 變成 companion；forum 180348（2026-12-09）legacy Ultra 用戶回報 dashboard 用量頁消失，社群結論是 UX 只改成 combined 方案，官方未回。歷史對照：forum 165462（2026-07-13, staff Dean Rie）還說 Cursor 與 grok build 是分開帳號計費。官方文件（2026-12-08）只說 legacy 方案去 dashboard 的 Spending tab 看用量，沒提 TUI `/usage`。
- 生態圈同型問題（第三方 app 讀同一份 token）：`stablyai/orca` PR #60937 說 Cursor token 打 xAI `cli-chat-proxy.grok.com/v1/billing` 會 401，必須改打 Cursor `api2.cursor.sh/aiserver.v1.DashboardService/{GetCurrentPeriodUsage,GetPlanInfo,GetHardLimit}`；`omacom/omarchy` issue #22725 / PR #22728 同樣遇到 `Sign-in expired` 與空額度。也就是「Cursor 登入的額度只存在 Cursor RPC」是上游共識，`grok usage` 就是走那條。
