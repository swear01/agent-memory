---
title: NFS checkout 的 Git push 卡在 D state：用本機 bare transport 推送原 commit
scope: tools/git
tool: git
status: verified
updated: 2026-12-28
---

NFS 上的 checkout 執行普通 `git push`，曾長時間停在 `D`／`rpc_wait`。加上 `-c core.bare=true` 後，`send-pack` 仍在等 NFS，但 `git cat-file` 讀新 commit 正常。沒有完整定位 NFS 根因，不能當成 CPU 不足或測試失敗。

已驗證的替代做法：確認並停止自己卡住的 push 程序，在本機檔案系統建立沒有 checkout 的 bare repo，用 alternates 借用既有的 object store，直接推送完整 SHA。這不會重建 commit，也不改主 checkout 或全域 Git 設定。

```bash
git init --bare "<local-transport>"
printf '%s\n' "<common-git-dir>/objects" > "<local-transport>/objects/info/alternates"
git --git-dir="<local-transport>" push "<remote-url>" "<tested-sha>:refs/heads/<task-branch>"
```

- 完成後另外查詢 remote ref，確認等於原 SHA，再建立 PR。
- 原 object store 仍要可讀；讀取 object 本身也卡住時，不保證有效。
- 不要用刪別人的 lock、改 shared classes、reset dirty checkout 或改 remote URL 來繞過。
- 原 task branch 的 tracking ref 不會自動設定，NFS 恢復後再 fetch 補上。
