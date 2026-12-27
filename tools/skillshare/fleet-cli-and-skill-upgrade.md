---
title: "Skillshare 升級：doctor 顯示的可升級版本落後，以及自行維護的 skill"
scope: tools/skillshare
tool: skillshare
status: active
updated: 2026-12-28
tags:
  - skillshare
  - fleet
  - upgrade
---

- `skillshare doctor` 顯示的可升級版本曾落後於實際 release，要看實際執行檔、`skillshare version` 和 skill 自己的版本欄位。
- `skillshare upgrade --cli` 只升 CLI；用 `--force` 前先看會覆寫什麼。
- Windows 的 Git、SSH 與 PATH 問題見 [Windows 上的 git／gh 認證](../windows/cli-path-gh-auth-and-winget.md)。
- 已改成 [自行維護](locally-maintained-skill.md) 的 skill 從自己的來源更新，不要用 `skillshare upgrade --skill`。
- `.metadata.json` 只有排序變化，不代表其他 skill 升級。

私人細節：用 `qmd.sh --private` 搜尋「Skillshare fleet 升級」
