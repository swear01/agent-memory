---
title: Codex 沙箱開不了本機 SQLite 索引，agent 改把整份快取複製到 /tmp
scope: tools/codex
status: active
updated: 2026-12-28
tags: [codex, sandbox, bwrap, writable_roots, sqlite, tmpfs, qmd]
---

**症狀**：`/tmp` 出現很多 `/tmp/<task>-*.XXXXXX` 目錄，連模型快取一起複製時每份可達數 GB；或索引工具報 `unable to open database`。是 agent 自己在沙箱裡複製索引，修法是把索引目錄加進 `[sandbox_workspace_write]` 的 `writable_roots`，重開 session。

- `writable_roots` 裡若有「存在但目前帳號不可寫」的路徑，bwrap 綁不進去，**那台主機的 Codex 沙箱會整個起不來**。多台主機共用 home 時容易踩到。由腳本產生清單，並排除這種目錄。
- `read-only` 沙箱和自動審核的 guardian 子代理（0.172 會把寫入權限降為唯讀）無法靠這個設定開洞，改用 `grep` 直接搜來源檔。
- 在 session 紀錄搜目錄名稱時，guardian 的紀錄也會出現同一段指令，因為它在審核；真正執行的是主 session。
- 非得複製時，只複製索引檔與設定，不含模型快取，用完清掉。
