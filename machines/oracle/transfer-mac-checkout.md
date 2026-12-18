---
name: oracle-transfer-mac-checkout
description: Oracle (swever) transfer_MAC checkout lives at ~/transfer_MAC on main; skills submodule had diverged local history
metadata:
  type: project
---

Oracle（hapi machine swever，使用者 ubuntu）唯一的 transfer_MAC checkout 在 `~/transfer_MAC`，停在 main。2026-12-18 從 `~/.agent-worktrees/transfer_MAC/agent-home-hygiene` 搬過來。那個目錄原本是主工作區，停在已關閉的 PR #67 branch 上，本地 main 落後 212 個 commit，所以在那裡 render 會產生舊設定。

`.skillshare/skills` 子模組的本地 main 曾經和 origin/main 分叉：279 個本地 commit 裡，237 個已經以其他 SHA 存在於上游，其餘 4 個也已被上游取代。舊狀態備份在本地 branch `backup/oracle-local-20261218`（沒有 push）。這台的 skillshare source 是 `~/.config/skillshare/skills`，不是這個子模組。

**Why:** checkout 停在舊 branch 時，`sync-ai-agent-configs.py` 會悄悄產生舊設定。
**How to apply:** 在 Oracle 上 render 之前，先 `git -C ~/transfer_MAC pull --ff-only`，並確認在 main。子模組的本地 main 仍停在舊的 22dd71e；要在子模組裡改東西，先 reset 到 origin/main。相關：[[reasoning-effort-levels]]。
