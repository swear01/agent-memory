---
title: Grok Build（Cursor 登入）TUI /usage 不顯示訂閱額度
scope: tools/grok-build usage quota display
status: verified
updated: 2026-12-22
---

用 Cursor 訂閱登入 Grok Build（`~/.grok/auth.json` 只有 `cursor::session`、`oidc_issuer: https://cursor.com`）時，TUI 內 `/usage` 的 **Usage limit** 分頁只印 `Usage limits are managed by your team.`，看不到訂閱剩餘額度。這個畫面不能用來判斷額度。

## 查額度的做法

- 用 `grok usage --json` 取得 Cursor 方案額度（給人看用 `grok usage`）。同一顆 binary 從 shell 執行即可。
- 輸出範例：`{"plan":"Pro","period":"monthly","usedPercent":54.17,"resetsAt":"2027-01-02T05:31:58Z"}`。
- 剩餘 = 100 − `usedPercent`。
- 在此登入型態下 TUI `/usage` 不可信。換 grok 版本前，先重新驗證它。
- 驗證版本：grok 2.0.21／public 1.0.112，設定 `[cli] channel = unified`，`grok update --check --json` 顯示已是最新。welcome 與 resumed session 都只顯示 team-managed 那句。

## 判斷依據

- 公開原始碼 `xai-org/grok-build`（Apache-2.0，快照約 2026-09，`SOURCE_REV 559751f`）的 `crates/codegen/xai-grok-login/src` 沒有 `cursor/` 模組，因此沒有 Cursor 登入與 Cursor 額度路徑。
- 公開版 `usage_modal.rs:763` 在 `!usage_visible` 時印 `Usage limits are managed by your team.`，只認 xAI 消費者 billing（`CreditBalance`）。
- `grok --debug` 開 `/usage` 時沒有 billing 請求，只有 `GetTeamAdminSettingsOrEmptyIfNotInTeam`。這表示此 build 把 Cursor 登入當成非消費者 billing 帳號。
- 同帳號的 `grok sessions list` 會警告 `cloud sessions: Your auth token is invalid or expired`。這是 chat proxy token 的問題，與額度顯示無關。
- 第三方工具的同型問題：同一 token 打 xAI `cli-chat-proxy.grok.com/v1/billing` 會 401。改打 Cursor 的 `api2.cursor.sh/aiserver.v1.DashboardService/{GetCurrentPeriodUsage,GetPlanInfo,GetHardLimit}` 才能取得額度（見 stablyai/orca PR #60937；omacom/omarchy issue #22725 同樣遇到 `Sign-in expired` 與空額度）。
- 上游共識：Cursor 登入的額度只存在 Cursor RPC，`grok usage` 走的就是這條路徑。

## 回報管道

- GitHub 的 `xai-org/grok-build` 沒有開放 issues（`has_issues: false`），discussions 與 wiki 也都關閉，CONTRIBUTING 不接受外部 PR 與 issue。不要在那裡開 issue。安全漏洞走 HackerOne（`hackerone.com/x`）。
- 一般 bug 依官方文件 https://grok.com/help/troubleshooting/reporting-bugs ，到 `forum.cursor.com` 的 Bug Reports 分類發文（`forum.cursor.com/c/support/bug-report/6`），並附上 Request ID（Chat 的 ⋯ 選單）。
- 或在 TUI 用 `/feedback <msg>` 直送團隊。官方說這是回報 bug 最快的路徑；`features.feedback` 預設為 true，送出失敗時內容會存進 Drafts。
- forum 發文需要使用者本人帳號登入，agent 無法代為發文。

## 官方狀態（未確認）

- 官方在 forum 承認行動版目前沒有 usage 畫面，團隊正在新增。桌面版有使用量圈，位置是 `Settings → Agents → Usage Summary → Always`。
- 官方宣告 Cursor 已併入 Grok Build，TUI 定位為 companion。
