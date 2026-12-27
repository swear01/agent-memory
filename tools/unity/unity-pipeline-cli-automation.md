---
title: "Unity Pipeline CLI (com.unity.pipeline)：0/0 passed、Main thread operation timed out、指令跑到別的 Editor"
scope: tools/unity
status: active
updated: 2026-12-28
tags:
  - unity
  - unity-cli
  - unity-pipeline
  - automation
  - editor-scripting
  - run_script
  - domain-reload
---

## 先確認連到正確的常駐 Editor

專案 `Packages/manifest.json` 需載入 `com.unity.pipeline`，可用 `unity pipeline install --project-path <project-root>`。CLI 位於 `~/.unity/bin/unity`。用常駐 Editor，避免同專案的 batchmode 鎖衝突；Editor 開著時手改 YAML 會被覆寫。Prefab 用 live Editor 的 `PrefabUtility.LoadPrefabContents` / `SaveAsPrefabAsset`。

- CLI 1.0.0-beta.13 的 `--project-path` 放在 `--` 之前，例如 `unity command eval --project-path <project-root> -- '<code>'`。放後面會當作 command 參數，可能回 `set_autotick has no parameter --project-path`。
- 多個 Editor 時，目標的 Pipeline 未 ready 可能由其他 Editor 回答，甚至作用在別的專案。先用唯讀 `editor_status`／`eval` 對回應 `data.target.projectPath`，不符不送突變指令，直至目標匹配。在每次指令後也核對實際 target。
- 用 `unity status`、`unity pipeline list` 或 `unity command editor_status`。Pipeline 0.8.0-exp.1 沒有 `unity command status`，它會回 `Command Not Found` 並污染 Console。待確認有哪些指令時用 `unity command` 或 `unity command --query prefab`。背景 Play 幀停住時可用 `Application.runInBackground = true`，再看 `Time.frameCount`／Game View 截圖確認已更新。

## 指令回覆不等於執行狀態

| 現象 | 查證與處理 |
| --- | --- |
| `run_tests -- --mode editor --async_tests true` 回 `0/0 passed` | 用同一目標輪詢 `test_status`，核對是本次測試且完成預期數量。前一輪 running 時不送下一輪。`--filter` 當時一次只接一個類別名，`A\|B` 回 0/0。 |
| `recompile_status` 回 `up_to_date` | 沒有需要重編的腳本時，可視為成功終態；不要只等 `completed`。 |
| `eval` 回 `Main thread operation timed out after 5000ms` | 讀檔案、`EditorBuildSettings`、`isDirty` 等，操作可能已完成。不要再送未對帳的寫入。 |
| `run_script` 搜尋逾時且後續 503 settling | CLI 停止等待，Editor task 仍可能在跑。不要送第二次；沿 process/Console/實際任務確認。曾需正常關閉該 Editor 後再開才恢復，別直接重跑同一個長搜尋。 |
| `quit` 在 Edit Mode 報 `PipelineQuitScheduler`，`delayCall` 也不動 | Unity 6000.4.7f1／Pipeline 0.8.0-exp.1 實測。先確認目標 process、`isPlaying`、`isCompiling`、所有場景 `isDirty`。允許關閉且資料已保存時，在該 Editor 直接 eval `UnityEditor.EditorApplication.Exit(0)`。回覆可能是 `Invalid response format from Pipeline server`，以 process 消失為證據。 |

- Unity Test Runner 的失敗細節在 macOS 的 `~/Library/Application Support/<Company>/<Product>/TestResults.xml`。測試中留下的 `Debug.Log` 可能觸發 `Unhandled log message` 失敗，提交前移除。
- `unity command quit` 可能回報 failed，但 Editor 仍在退出；先看程序。
- 測試狀態一直是 `running`，不代表測試在跑。先看 Editor 是否真的在 Play、CPU 是否有負載；確認閒置後取消那次執行，沿用同一個 Editor 重跑。
- 建置成功卻回報 error 時，先讀 Console 內容。建置期間輪詢狀態，連線中斷會被 Pipeline server 記成 error。
- `capture_game_view` 的相對路徑以 `Assets/` 為根，`Temp/x.png` 會存到 `Assets/Temp/x.png`。以回應的 `savedPath` 為準，用完刪掉。
- 為了讓背景 Play 前進而打開 `runInBackground`，可能連 `ProjectSettings.asset` 一起改掉。提交前看 diff。
- `open -g -j` 隱藏啟動 Editor 仍會跳到前景（第一次開某個 worktree 時尤其會）；已開啟的 Editor 重新編譯與測試則不會。使用者在用電腦時沿用已開的 Editor。

長時間計算不要放在 Editor 裡跑，見 [無頭模擬](../games/platformer-solver-and-input-tolerance.md)。
