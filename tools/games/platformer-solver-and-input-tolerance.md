---
title: 平台遊戲關卡：脫離 Unity 用 dotnet 模擬、搜尋捷徑與評估輸入容錯
scope: tools/games
status: active
updated: 2026-12-28
tags: [platformer, level-design, shortcut, solver, A-star, input-tolerance, unity, dotnet]
---

前提是玩家控制器與關卡資料是純 C#、不依賴 `UnityEngine`。

## 建立模擬

- **不要在 Editor 裡算。** Pipeline `eval` 5 秒就回 timeout，但工作仍在跑，Editor 會卡住；`run_script` 丟到 `Task.Run` 也沒用。背景執行緒還在跑時觸發 recompile，domain reload 會一直等，只能 kill 自己的 Editor（先確認它不是 [Licensing Client](../unity/licensing-client-launchagent.md) 的父程序）。
- 測試專案目標是 net10.0、本機只有 .NET 9 SDK 時 `dotnet test` 不能跑，`-p:TargetFramework` 覆寫也沒用；改在 Unity Edit Mode 跑，或安裝 .NET 10。macOS 用 Homebrew 的 .NET 10 要設 `DOTNET_ROOT=/opt/homebrew/opt/dotnet/libexec`。

## 搜尋

- 開 server GC 加平行展開，比在 Editor 內快約 10 倍。
- 整房 BFS 狀態會爆。用分段目標加禁止區域，做最佳優先搜尋。粗搜可用 6 幀為一步的巨集動作（左右／不動 × 跳／不跳），狀態鍵在地面用整數位置，空中用較粗的格。
- 危險若只隨玩家動作改變、不隨時間改變，A* 合併狀態只需位置、速度、角色狀態與平台位置。
- 測「這段牆是否必要」時，蹬牆有觸發距離，要把牆旁那一欄也禁掉，否則會誤判成不需要。

## 輸入容錯

- 對每個輸入量「可提早或延後幾幀仍能過關」。60 Hz 下可用的分級：≤3 幀太緊，4–12 幀適中，≥13 幀寬鬆。
- **搜尋出的路線視窗被誤判成 1 幀。** 最短路線常用空中急停等技巧。替方向變換加成本，刪掉多餘繞路，多組搜尋設定取最寬鬆的路線，再加上真人錄製的路線。
- **單用「位置錨定」重放後續輸入，會誤判緩衝跳。** 例如實際 ±3 幀可過卻判成 1 幀。改成「位置錨定或保持節奏」任一能恢復即算成功。

## 設計檢查

- 右牆只有 1 格厚時，玩家可能從底下的縫鑽出去換關，改用 2 格厚。
- 選危險物的位置時，先錄好路線，再逐一加上候選危險物重播。所有設定都能過，代表路線根本沒經過那裡。

## Unity 實機重播

- 掛在場景物件上的重播協程，換 scene 時會被銷毀，`finally` 也不會執行。在 `SceneManager.activeSceneChanged` 還原 `InputSystem.settings`、移除虛擬鍵盤並回報結果。
- 跨關重播改用靜態腳本，在 `InputSystem.onBeforeUpdate`（只處理 Dynamic update）依控制器時間排入鍵盤狀態，並設定 `Time.captureDeltaTime` 為固定步長。

私人細節：用 `qmd.sh --private` 搜尋「platformer solver and input tolerance」。
