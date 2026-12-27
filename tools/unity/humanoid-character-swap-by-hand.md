---
title: Unity 替換角色模型：Kenney FBX 匯入設定、播放動畫時骨架膨脹、面向相反
scope: tools/unity
status: active
updated: 2026-12-28
tags: [unity, fbx, humanoid, avatar, animator, manual-import, kenney]
---

# Unity 手動替換角色模型

以 Unity 6000.6.0f1 和 Kenney Animated Characters Survivors 為例；沒有從頭重跑過完整流程，數值只適用這包素材。

- 檔案：`Model/characterMedium.fbx`、`Animations/idle.fbx`／`run.fbx`／`jump.fbx`、`Skins/zombieA.png`。
- Model：Scale Factor `0.28`、Convert Units 與 Bake Axis Conversion 開啟。**先 Apply Model，再到 Rig** 建立 Humanoid／Create From This Model。
- 動畫：只留真正的 Idle／Run／Jump Clip，移除 Targeting Pose。依片段名選，不要直接取第一個（常是 `Root|0.Targeting Pose`）。Root Transform 設 Bake Into Pose。
- **播放動畫時骨架放大。** 改過單位或縮放後，舊的 Avatar 映射還在；單純 Reimport 不一定會清掉，綠色 Avatar 標記也不代表尺寸正常。用 Configure → Mapping Clear → Pose Sample Bind-pose → Mapping Automap → Pose Enforce T-Pose → Apply／Done，再預覽。仍有問題就把原始 FBX 匯入新資料夾，先定尺寸再建 Rig。另一個原因是根骨骼帶 100 倍的 scale 曲線：設 `ModelImporter.removeConstantScaleCurves = true`。
- **朝向錯誤。** 角色外層 Transform 保持 0／0／1，只把內部模型轉到 +Z（這包素材是 Y `180°`），存在 Prefab 裡。不要在 Player 程式加固定補償。

私人細節：用 `qmd.sh --private` 搜尋「Unity 模板 手動換皮」。
