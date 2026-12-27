---
title: Grok Build 用 Cursor 登入時，/usage 只印 Usage limits are managed by your team
scope: tools/grok-build
status: active
updated: 2026-12-28
tags: [grok-build, cursor, usage, quota, billing]
---

# Grok Build（Cursor 登入）看不到訂閱額度

用 Cursor 訂閱登入（`~/.grok/auth.json` 只有 `cursor::session`、`oidc_issuer: https://cursor.com`）時，TUI `/usage` 的 **Usage limit** 分頁只印 `Usage limits are managed by your team.`。這個畫面不能用來判斷額度。

## 查額度

- 在 shell 執行 `grok usage --json`（給人看用 `grok usage`），回傳 `{"plan":"...","period":"monthly","usedPercent":N,"resetsAt":"..."}`。剩餘 = 100 − `usedPercent`。
- 驗證版本：grok 2.0.21／public 1.0.112，`[cli] channel = unified`。換版後先重驗 TUI。
- 桌面版有用量圈：`Settings → Agents → Usage Summary → Always`（官方論壇說法，未驗證）。

## 原因

- TUI 的額度畫面只認 xAI 消費者 billing，把 Cursor 登入當成非消費者帳號：`grok --debug` 開 `/usage` 時沒有 billing 請求，只有 `GetTeamAdminSettingsOrEmptyIfNotInTeam`。公開原始碼 `xai-org/grok-build`（2026-09 快照）也沒有 Cursor 額度的路徑。
- 第三方工具同樣會遇到：同一 token 打 `cli-chat-proxy.grok.com/v1/billing` 回 401，要改打 `api2.cursor.sh/aiserver.v1.DashboardService/{GetCurrentPeriodUsage,GetPlanInfo,GetHardLimit}`（見 stablyai/orca PR #60937；omacom/omarchy issue #22725 的症狀是 `Sign-in expired` 與空額度）。
- `grok sessions list` 警告 `cloud sessions: Your auth token is invalid or expired` 是 chat proxy token 的問題，和額度無關。

## 回報管道

- `xai-org/grok-build` 沒有開 issues 和 discussions，也不收外部 PR。安全漏洞走 HackerOne（`hackerone.com/x`）。
- 一般 bug 在 TUI 用 `/feedback <msg>`，官方說最快；或由使用者本人登入 `forum.cursor.com/c/support/bug-report/6` 發文，附 Request ID（Chat 的 ⋯ 選單）。說明：https://grok.com/help/troubleshooting/reporting-bugs
