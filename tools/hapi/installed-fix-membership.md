---
title: "版本已更新仍要確認修補存在於實際產物"
scope: tools/hapi
status: active
updated: 2026-12-22
---

# 版本已更新仍要確認修補存在於實際產物

症狀：版本已更新，但使用者仍看到舊的 mid-turn steer 行為。曾查到候選修補不在當時的 HEAD，上游 PR 仍為 OPEN。

沿修補 commit、分支納入狀態與實際安裝產物核對行為，不能只看版本號或 PR CI。上游未合併，不代表本地沒有另外 cherry-pick，所以最後仍要查實際內容。
