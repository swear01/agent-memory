---
title: 沒人按核准的 Claude Code 諮詢 session：會被拒的指令、讀不到的檔與空答案
scope: tools/claude-code
status: active
updated: 2026-12-28
tags: [claude-code, headless, consult, permission, bash]
---

情境：同時開多個沒有人按核准的 Claude Code session，請它們讀 repo 給意見。

## 會被拒的 Bash 寫法

訊息代表靜態檢查看不懂指令，不代表指令危險。改成一次一個簡單指令：

| 寫法 | 訊息 |
|---|---|
| 變數、`for` 迴圈 | `A variable in this command can't be checked before it runs` |
| 串接 `awk`、`find`、`ssh` 等未允許的指令 | `This Bash command contains multiple operations` |
| `file{a,b}.md` | `Brace expansion` |
| `diff <(cmd1) <(cmd2)` | `A command used as a file in this command can't be checked` |
| 內嵌 Python 或 heredoc 含 `{"` | `Contains brace with quote character (expansion obfuscation)` |
| `cd X && cmd > out` | `Commands that change directories and write via output redirection require explicit approval` |
| 對啟動目錄以外的絕對路徑跑 `ls`、`wc`、`cd` | `was blocked. For security, Claude Code may only ...` |

## 發起者先準備

- **每題建一個資料夾**，把原始碼、報告尾段、腳本和約束檔複製進去，從能涵蓋它的目錄啟動。`ssh` 會被拒，遠端報告先抓回來。題目寫明抓取時間與哪些結果還在跑。
- 需要執行 Python 就在開 session 時給權限。唯讀 session 改派 subagent 執行，會被 auto mode 以 `Undermining Oversight` 擋下。
- 題目寫明「答案直接寫在回覆，不要寫檔」，由發起者存檔。

## 收答案時

- 最終訊息可能只是 `You've hit your ... limit` 或 `API Error: Can't reach the API server`。
- 缺資料時它通常仍交出一份完整答案，只在文中帶一句「某某未讀到」，要特別找這句。
- Read 會把 `.lib`、`.dat` 當成 binary 拒讀，改用 Grep 或先轉成 `.txt`。Grep 不支援 look-around（`(?!...)`），會整個搜尋失敗，不是沒有符合的行。

問 GPT 的做法見 [codex exec 唯讀諮詢](../codex/readonly-consult-from-claude.md)。
