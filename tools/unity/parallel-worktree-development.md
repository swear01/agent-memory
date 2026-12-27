---
title: 多個 agent session 並行開發 Unity 專案：build 改寫資產、PlayerPrefs 共用、每個 PR 都衝突在測試數量
scope: tools/unity
status: active
updated: 2026-12-28
tags: [unity, claude-code, worktree, unity-pipeline, WebGL]
---

# 多個 agent session 並行開發 Unity 專案

## 每個 worktree 一個 Editor

- 每個 session 在自己的 worktree 開 Editor：`open -g -j -n -a <editor-app> --args -projectPath <worktree-root>`。所有 `unity command` 都帶 `--project-path <worktree-root>`，放在 `--` 之前。
- 同時開四個 Editor 可以各自跑 Pipeline 測試與 WebGL build。收工時逐一確認 `isPlaying == false`、沒有 dirty scene，再 `EditorApplication.Exit(0)`。
- WebGL build 會改寫 `Assets/DefaultVolumeProfile.asset`、`UniversalRP.asset`、`UniversalRenderPipelineGlobalSettings.asset`、`ProjectSettings.asset`。與功能無關就在 commit 前還原，不要用 `git add -A`。
- 建置途中不要併入新的 C# 改動，該次建置要整個重來。停掉舊建置時，先確認驅動腳本本身也結束了，否則兩輪會同時跑。
- PlayerPrefs（例如遊戲存下的按鍵設定）由同一專案的所有 Editor 共用，不分 worktree，別的 session 的測試會改掉它，見 [測試隔離](fast-and-isolated-tests.md)。

## 並行 PR 與共用 repo

- **每個 PR 都在同一行衝突。** 建置腳本或文件寫死了測試數量。依序合併，後面的 PR 併入 main，兩邊數量相加，再重跑完整建置與測試。
- `git pull --ff-only origin main` 回 `Diverging branches can't be fast-forwarded`，可能只是 checkout 被別的 session 切到其他分支。先看 `git branch --show-current` 與 `git worktree list`，不要切換別人在用的 checkout。
- session 因 `ENOTFOUND` 或 `You've hit your session limit`（HTTP 429）中斷時，worktree 內的進度仍在。恢復後請同一個 session 或 agent 檢查狀態再繼續，不必另開。

私人細節：用 `qmd.sh --private` 搜尋「Web 建置 發布入口 定版」。
