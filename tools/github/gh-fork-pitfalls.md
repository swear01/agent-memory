---
title: gh 在 fork 上的陷阱：PR 開到上游、already exists、Pull requests are disabled for this repository
scope: tools/github
status: active
updated: 2027-01-01
tags: [gh, fork, pull-request, upstream, graphql, rest]
---

# gh 在 fork 上的陷阱

## 協作者邀請還在清單，不代表仍有效

先用 `gh api user --jq .login` 核對受邀帳號。用 `gh api --paginate user/repository_invitations --jq '.[] | {repo: .repository.full_name, expired, permissions}'` 查邀請，再用 `gh repo view <owner>/<repo> --json viewerPermission` 查實際權限。實測已過期的邀請仍會列出，邀請的 `write` 和目前的 `READ` 可以同時成立。若只有過期邀請，請維護者重新邀請原帳號，接受後再查權限。

取得寫入權限後，原本靠權限拒絕擋下的誤推可能成功。推送前用 `git remote get-url --push --all <remote>` 核對目的地是自己的 fork；上游 PR 明列 `--repo <upstream-owner>/<repo> --head <fork-owner>:<branch>`。能寫入不等於獲准合併，個人庫的自動合併規則不要套到上游。

## `gh pr create` 把 PR 開到了上游

在 fork 的 checkout 執行 `gh pr create`，沒指定 repo 時預設可能是上游，PR 就開到第三方的公開 repo。多個 session 各犯過一次；這是對外公開的動作，關掉後紀錄仍在。

- 開 PR 前先看 `gh repo view --json isFork,parent`。是 fork 就明確指定：`gh pr create --repo <owner>/<fork> --base <branch> --head <branch>`。
- 開完看回傳的 URL 屬於哪個 repo。開錯就留言說明並關閉，到正確的 repo 重開，並告訴使用者。

## `gh repo fork` 回報另一個 repo「already exists」

- **症狀：** `gh repo fork <上游>` 印出 `<你>/<別的名字> already exists`，新的 repo 沒有建立。
- **原因：** 同一帳號在同一個 fork network 只能有一個 fork。以前 fork 過同源的另一個 repo 就會占掉名額，名稱不同也一樣。
- **做法：** 建一個獨立的公開 repo，把上游的特定 commit 推上去，再開自己的分支。要真正的 fork 才需要先把舊的 detach 或刪除。
- 比對新分支與上游的 GitHub tarball 時，若上游用 `export-subst` 把 commit id 寫進檔案（例如 `.gitcommit`），那一個檔案會不同，屬正常。

## `gh pr` 報「Pull requests are disabled for this repository」

在一個 fork 上，`gh pr create`、`gh pr comment` 回 `GraphQL: Pull requests are disabled for this repository. (repository.pullRequest)`，但 PR 功能其實可用。REST 正常，改走 `gh api`：

- 開 PR：對 `repos/<owner>/<repo>/pulls` 送 `title`、`head`、`base`、`body`。
- 留言或觸發審查：對 `repos/<owner>/<repo>/issues/<n>/comments` 送 `body`。
- 合併：`gh api -X PUT repos/<owner>/<repo>/pulls/<n>/merge`；有衝突時回 405。

原因沒有查明。約七週後同一個 repo 的 `gh pr checks` 可以用，所以先試一般指令，失敗再換。
