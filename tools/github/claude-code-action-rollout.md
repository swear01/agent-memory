---
title: Claude Code GitHub Action 多 repo 佈署
scope: tools/github
tags: [claude-code-action, github-app, secrets, pr-review]
status: active
updated: 2026-12-28
---

已知的基本設定（App、secret、`claude.yml`）之外要注意：

- 安裝 Claude GitHub App 和設定 secret 由帳號擁有者本人做，agent 不代為授權，也不輸入憑證。
- `issues` 只觸發 `opened`。加 `assigned` 會讓含 `@claude` 的 issue 每次指派都重跑、多耗額度。
- secret 用 `CLAUDE_CODE_OAUTH_TOKEN`（`claude setup-token` 產生）走的是訂閱額度。
- Claude 本身無法修改 `.github/workflows/` 下的檔案（GitHub App 權限），workflow 調整要由人或另一個 agent 推。

觀察到的限制：

- 個人帳號沒有 account-level Actions secret，只能每個 repo 各設一次；org 可用 `gh secret set --org <org> --visibility all` 一次設定。
- `gh api user/installations` 用 `gh` 的 OAuth token 會回 403（需要 GitHub App 的 user access token），無法用 CLI 確認 App 是否安裝；看 https://github.com/settings/installations 。
- 用 contents API 直接寫 main 回 409 `Required status check "<name>" is expected.`：改走 branch + PR。
- fork 預設停用 Actions；重新啟用後所有上游 workflow 一起生效，需逐一檢查哪些依賴 fork 沒有的 secret 或會對外發佈（例如 ghcr image push）。

## 公開 repo 的加固與常見誤判

- action 自己會檢查留言者的寫入權限（`permissions.ts`），所以審查 bot 說「唯讀成員也能觸發」不成立。
- `claude-code-action` 和 `actions/checkout` 都釘 commit SHA。checkout 可加 `persist-credentials: false`，留言審查仍正常（推 commit 沒測過）。
- `concurrency` 放在 job 裡並設 `cancel-in-progress: false`。放 workflow 最外層時，沒提到 `@claude` 的留言也會擠掉排隊中的請求。

## 只做審查時收窄權限

官方 Action 會把 GitHub token 寫進 checkout 的 git config，Claude 的讀檔工具讀得到，而 PR 內容不可信。只需要審查時：

1. 確認留言者是 repo 擁有者、PR 來自同一個 repo，並記下 head SHA。
2. 用固定版本的 Claude Code CLI，停用工具，diff 只從 stdin 送入，要求結構化輸出，格式不對就失敗。
3. 由另一個步驟貼留言，貼之前再核對 head SHA 沒變。

私人細節：私人庫 `profile/pr-review-preferences.md`
