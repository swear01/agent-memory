---
title: "Codex 的指令沒有執行：含 rm -f 被拒、工作目錄不存在、JS exec 樣板字串引號錯誤"
scope: tools/codex
status: active
updated: 2026-12-28
tags: [codex, exec, rm, workdir, exec-policy, javascript, heredoc, quoting]
---

- **`rm -f style commands are not permitted`**：政策掃整段腳本的文字，連 `trap 'rm -rf "$tmp"' EXIT` 也算，整段都不會執行。原因是 `approval_policy = never`：Codex 不能問人就直接拒絕，`danger-full-access` 也一樣；改成 `on-request` 會改為詢問，核准後照常執行，其他指令在 full access 下仍不詢問（0.180.0 實測）。包裝 Codex 的程式要做「全部自動同意」，就用 `on-request` 加 full access，由自己回覆核准，不要用 `never`。在 session 裡的 agent 要自動清理就用 Python 的 `tempfile.TemporaryDirectory()`；不要換寫法繞過，清不掉就留著並回報。
- **`Failed to create unified exec process: No such file or directory`**：`workdir` 不存在。context 壓縮後特別容易又用回舊路徑，每次呼叫明確指定。

## JavaScript exec 的樣板字串

Codex 用 `tools.exec_command({cmd: ...})`，把 shell、heredoc 或 Markdown 寫在樣板字串裡時出錯。

| 錯誤 | 原因 | 指令有沒有跑 |
|---|---|---|
| `Script failed`（0.0 秒）、`SyntaxError: Unexpected identifier '<字>'`、`Unexpected end of input` | 內文的 Markdown 反引號提早結束字串 | 沒有，修好可直接重送 |
| `ReferenceError: <變數> is not defined` | shell 的 `${var}` 被 JavaScript 當成插值 | 先確認前面的呼叫有沒有跑過 |
| Python 報 `unterminated string literal` | `\n` 先被換成真的換行，要寫成 `\\n` | 已執行，前面的步驟可能已生效 |

**`Script completed` 不代表指令成功**，只表示 JavaScript 跑完，要看每個結果的 `exit_code`。用 `Promise.allSettled` 併發時，失敗的指令也列為 `fulfilled`。
