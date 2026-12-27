---
title: "Skill 說明被截斷、config 的 ignore 排除不了整個 skill，專案設定也叫不回來"
scope: tools/skillshare
status: active
updated: 2026-12-28
tags: [skillshare, skills, frontmatter, yaml, skillignore]
---

## description 被截斷，或 skill 被略過

- 單行、未加引號的 description 含**冒號加空格**：Pi 報 `Nested mappings` 並略過該 skill，改法同下。
- 單行、未加引號的 description 含**空格加 `#`**：YAML 把後面當成註解，skill 仍會載入，只是觸發說明少了後半段，不會報錯。改成 `description: >-` 或加引號。
- 批次改 frontmatter 時只動 description 那幾行，改完看 diff；貪婪的正規表示式曾把內文一起吃掉。Python `textwrap` 折行要設 `break_on_hyphens=False`，否則 `backend-only` 會變成 `backend- only`。

## 排除整個 skill

- config.yaml 的 `ignore` 只處理 skill 內部的檔案，skill 仍會出現在各 target。要用來源根目錄的 `.skillignore`，加一行 skill 名稱。
- `.skillignore` 在 discovery 之前就隱藏 skill，專案設定的 `include` 叫不回來。只在某個專案打開，要把 skill 放在 skillshare 不同步的資料夾，再從 `<project>/.agents/skills/<name>` 做 symlink 過去，開新 session 後載入。
- `skillshare install <path> -p` 會複製一份，在專案內修改不會回到共用來源。專案的 `.skillshare/skills` 只是 skillshare 的來源，agent 不會讀。
