---
title: GitHub fetch 在 HTTPS 與 SSH 22 都逾時：改走 SSH 443 並加 HostKeyAlias，或用增量 bundle
scope: tools/git
status: active
updated: 2026-12-28
tags: [git, github, fetch, timeout, ssh, bundle]
---

# GitHub fetch 失敗時改走 SSH 443 或 bundle

HTTPS 的 `git fetch`／`ls-remote` 與經 SSH 22 的 `git fetch` 都沒有在時限內完成，但 GitHub API 和單獨的 SSH 22 認證都成功。這不足以判定是防火牆或 NFS，也不能說 SSH 22 連不上。不要直接重裝 Git、改憑證或改全域 remote。

只對這次指令改走 SSH 443：

```bash
git -c core.sshCommand='ssh -o BatchMode=yes -o ConnectTimeout=8 -o HostKeyAlias=github.com -p 443' \
  fetch ssh://git@ssh.github.com/<owner>/<repo>.git <ref>
```

`HostKeyAlias=github.com` 讓 SSH 使用已信任的 GitHub host key。沒加時主機驗證會失敗，應補上 alias，不要用 `StrictHostKeyChecking=no`。

## 那台機器不能 fetch，但能傳檔：增量 bundle

```bash
# 在能 fetch 的機器上，<HEAD> 是對方目前的 commit，來源端也必須有它
git bundle create x.bundle <HEAD>..origin/main
# 傳過去後，在對方的 repo
git bundle verify x.bundle
git fetch x.bundle refs/remotes/origin/main:refs/remotes/origin/main
git merge --ff-only origin/main
```

對方工作樹要乾淨，且 `git rev-list --count origin/main..HEAD` 為 0。bundle 不含 submodule 內容，要另外更新。

認證問題見 [Windows 上的 git／gh 認證](../windows/cli-path-gh-auth-and-winget.md)。NFS checkout 的 push 卡住見 [本機 bare transport](nfs-push-transport.md)。
