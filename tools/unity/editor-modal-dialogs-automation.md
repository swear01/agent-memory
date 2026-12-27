---
title: AI 驅動 Unity Editor 時的阻塞對話框（Safe Mode、Scene(s) Have Been Modified）
scope: tools/unity
tool: unity
status: active
created: 2026-10-31
updated: 2026-12-28
tags:
  - unity
  - unity-pipeline
  - automation
  - safe-mode
  - modal-dialog
---

# AI 驅動 Unity Editor 時的阻塞對話框

多個 AI session 各自在自己的 worktree 跑 GUI Editor、只透過 Unity CLI + `com.unity.pipeline` 操作時，Editor 跳出的 modal 對話框需要人點，會卡住 Pipeline。以下假設人只看不改，預期行為一律是「不存檔、從磁碟重載」；有人會在 Editor 手改場景時不適用，會丟掉未存改動。

## 三種對話框（Unity 6000.6.7f1 執行檔內的字串）

`Enter Safe Mode?`、`Scene(s) Have Been Modified`、`The open scene(s) have been modified externally`。

## 處理方式

- 啟動時加 `-ignoreCompilerErrors` 跳過 Safe Mode。編譯錯誤照樣進 Console，Pipeline 仍可連上讀取：
  `open -g -j -n -a /Applications/Unity/Hub/Editor/6000.6.7f1/Unity.app --args -projectPath "$PWD" -ignoreCompilerErrors`
  這個參數名稱已在 6000.6.7f1 執行檔字串中確認（`ignoreCompilerErrors`）。
- 已經卡在對話框的 Editor 不用去點：只結束自己 worktree 的 Editor 和 AssetImportWorker，再用上面的參數重開。

## 其他會卡住的對話框

- **強制結束後重開，Pipeline 一直連不上。** Unity 找到 `Temp/__Backupscenes`，跳出是否還原場景備份。確認沒有要留的未存改動，把它移到專案外再開。只處理自己 worktree 的 Editor。
- **從 6000.4 升到 6000.6，套件解析停住。** 6000.6 不再提供內建的 `com.unity.modules.vr`，而 `Packages/manifest.json` 還列著它。移除這一行再重開。重開後的錯誤若路徑帶舊的套件 hash，是殘留訊息。
- Editor 正開著某個場景時，不要從外部刪掉那個場景檔；曾有一次刪除後主執行緒就沒有回應（推測也是對話框）。

## 已驗證的修正（放在專案的 Editor script）

- `[InitializeOnLoad]` 在 `EditorApplication.update` 每個 tick 用反射呼叫 internal 的 `EditorSceneManager.ClearSceneDirtiness` 清掉 dirty；Play 中不動。實測 dirty scene + PlayMode 測試 12/12 無對話框；沒這個 hook 時主執行緒卡在 `ShowAlertDialog`，Pipeline eval 全部 `Main thread operation timed out`。
- 外部改檔必須在 `update` 內輪詢 `.unity` 的 mtime、變了就 `OpenScene(path, Single)`。不能靠 `AssetPostprocessor`（匯入晚於原生檢查）、不能節流到 1 秒、不能在 `isUpdating` / `isCompiling` 時跳過：原生 `HandleOpenScenesChangeOnDisk` 在同一個 tick 觸發，三種做法都實測讓 Reload/Ignore 對話框搶先。
- 自己用 `SaveScene` 存檔時不能重載（會讓場景 handle 失效）：`sceneSaved` 記下當下 mtime，之後 mtime 一致就不動。
- 判斷是否卡在對話框：`sample <pid> 2` 看主執行緒堆疊有沒有 `ShowAlertDialog`；macOS accessibility 看不到被隱藏的 Editor 視窗。
- 剛開的新 worktree 用 `cp -cR` 的 Library 可能先編譯一次、套件還沒解析完而出現缺 `Keyboard` / `JObject` 的錯誤；用 `-ignoreCompilerErrors` 開不會跳 Safe Mode，重啟一次 Editor 即可。
