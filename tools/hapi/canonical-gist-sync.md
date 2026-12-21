---
title: HAPI 文件只寫現況與通用規則；gist 已退役
scope: tool
tool: hapi
status: active
created: 2026-10-26
updated: 2026-12-21
tags: [hapi, gist, skill, docs]
---

# HAPI 文件規則

- 2026-12-21 起 HAPI 手冊的正本是 shared-skills 的 `hapi` skill（`operations.md`、`upgrade.md`、`swop.md`、`development.md`）。舊的 canonical gist 不再更新，`hapi-ctl.sh fetch-gist` 也已移除；歷史存在 `shelf/useless/hapi-gist-history`。
- 規則與陷阱寫進 skill，症狀與事故寫進這個記憶庫，版本部署紀錄寫在 GitHub Release。
- 使用者 2026-12-08 的要求：文件不寫只對單一 PR、issue、版本或事故成立的規則（「這種 non general 的本來就不該寫」）。仍需要的教訓改寫成「症狀加做法」。
- 刪除看似長期政策的單一案例前先查現況，條款可能早已過時。

Related: [[supervisor-safe-operations]]
