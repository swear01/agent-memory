---
title: "Claude Code 每條 Bash 都 exit 1：/tmp 使用者配額滿，但命令可能已執行"
scope: tools/claude-code
status: active
updated: 2026-12-28
tags: [claude-code, EDQUOT, Disk quota used up, tmp, tmpfs]
---

訊息是 `Disk quota used up: a test write beside this command's output file, on the volume holding /tmp/claude-<uid> … failed with EDQUOT`。同一帳號在該主機上的所有 session 都會中招。

- **exit 1 不代表命令沒跑。** 實例中 commit、push、改檔都已生效。先讀回狀態再決定要不要重跑。
- **Bash 仍可用，只是輸出遺失。** 把輸出導到其他磁碟，再用 Read 讀檔：`{ cmd1; echo rc=$?; } > ~/.cache/diag.txt 2>&1`。Bash 仍顯示 exit 1，成敗以檔案裡的 rc 為準；檔案不存在就當作未確認。工具自己的暫存另外設 `TMPDIR=/var/tmp/...`。`dangerouslyDisableSandbox` 沒有用。
- **根治**：找出佔配額的舊目錄，用 `lsof` 和 `ps` 確認沒有程序在用，取得同意後刪除。Bash 會直接恢復，不必重開 session。以 `CLAUDE_CODE_TMPDIR=<其他磁碟的目錄>` 重開 session 也許可行，未驗證。
- 派平行工作時寫明繞法；不知道的 worker 會回報「Bash 完全不能用」並停工。

配額的查法見 [tmpfs 使用者配額](../systemd/tmpfs-quota-and-journald-disk-full.md)。
