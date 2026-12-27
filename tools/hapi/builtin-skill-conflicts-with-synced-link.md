---
title: HAPI 新 session 一啟動就退出：內建 skill 與 Skillshare 的同名連結衝突
scope: tools/hapi
status: active
updated: 2026-12-28
tags: [hapi, skillshare, skill, codex, pi, symlink]
---

**症狀：** 升級到自帶 `hapi-session-control` 的版本後，建立 session 失敗。runner log 有 `Refusing to replace user-managed skill`；Pi 則報 skill 被遮蔽。原因是 Skillshare 已放了同名連結。

**做法：** 先確認手上的版本自帶安裝器，再讓 HAPI 自己安裝：從 Skillshare 的來源移除該 skill 並同步到各台；只想先恢復單機時，在 Skillshare 的本機排除清單加入這個名稱。不需要重啟 runner，執行中的 session 不受影響。

- 移除來源檔案後，`skillshare pull` 可能因偵測到本機刪除而拒絕。確認差異只有這個 skill，再用 Git 快轉到已發布版本，然後 `skillshare sync`。
- 檢查：建立新 session 並收到模型回覆；runner 顯示正常不算。
