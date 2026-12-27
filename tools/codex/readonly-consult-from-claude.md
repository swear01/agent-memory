---
title: 從 Claude Code 用 codex exec 問 ChatGPT（唯讀諮詢）
scope: tools/codex
tool: codex
status: active
updated: 2026-12-28
tags: [codex, consult, second-opinion, read-only]
---

搜尋關鍵字：問 ChatGPT、問 GPT、consult GPT、second opinion、codex exec read-only、gpt-6.2-sol。

```bash
codex exec -m gpt-6.2-sol -s read-only --skip-git-repo-check -c model_reasoning_effort=high \
  -o $S/answer.md - < $S/ask.md > $S/log.txt 2>&1
```

- 在非 git 目錄少了 `--skip-git-repo-check` 會立刻退出：`Not inside a trusted directory and --skip-git-repo-check was not specified`。
- 能上網查，不會改檔。high effort 大約 5–25 分鐘，放背景執行，等的時候做別的事，不要輪詢。
- 題目裡寫明「不要用 heredoc，用 `python3 -B -c '…'`，只用標準函式庫」。唯讀沙箱在 macOS 會擋 heredoc、SSH 與 SQLite 索引；遠端報告和筆記內容先存成檔案給它讀。

怎麼問較準、哪些結論不能信，見 [請多個模型出最佳化點子](../llm/consulting-models-for-optimization.md)。

## 另開 Claude 當第二意見

用 Agent（`model: fable`, `effort: high`），只讓它出 idea、不實作；追問用 SendMessage 接續同一個 agent，比重開便宜。別名在新版剛推出時仍可能跑舊版，要更新 CLI、用完整 model id，並從輸出的 model 欄位確認。獨立 session 的限制見 [沒人按核准的諮詢 session](../claude-code/noninteractive-consult-limits.md)。
