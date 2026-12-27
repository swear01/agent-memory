---
title: Valheim 模組設定的坑：SkilledCarryWeight 遷移、TorchMod 亮度、誤觸 debug 鍵、PlantEasily 沒有右 Ctrl、ServerSideMap 雲端存檔例外
scope: tools/games
status: active
updated: 2026-12-28
tags: [valheim, mod, bepinex, jotunn, torchmod, skilledcarryweight, gale]
---

# Valheim 模組設定的坑

- **SkilledCarryWeight 1.5.0 升到 1.6.1 後，舊設定全部失效。** 舊版章節用零寬字元、Enabled 鍵也含零寬字元。新版改用 Jotunn `BindConfigInOrder`，章節有編號：`1 - Global`、`2 - Cart Mass`，技能也編號，而且隱藏的 None 技能仍占第 3 個，所以 Swords 是 `4 - Swords`、Run 是 `20 - Run`、Ride 是 `27 - Ride`。只刪零寬字元不夠，要改成新章節名。依據新版 DLL 與 Jotunn 2.30.2 的排序 helper，未在遊戲內實測。此版也移除了 Quick Cart，並修正力量腰帶加成。
- **TorchMod 1.0.1 調低營火強度卻沒變暗。** 它在 `Fireplace.Start` 寫 `m_baseIntensity`，之後 `LightFlicker.Awake` 又用 `Light.intensity` 蓋掉。改調 RGB 才有效，例如 `BepInEx/config/aedenthorn.TorchMod.cfg` 的 `FirePitColorLow = 35211AFF`、`FirePitColorHigh = 402014FF`。RGB 調的是周圍燈光，火焰核心仍可能亮。1.0.2 未驗證。
- **按到 Z／B 突然飛行或免材料。** 這是原版除錯模式寫死的鍵，不能設成 None。用 Server devcommands 時設 `Automatic debug mode = false`、`Automatic fly mode = false`、`Automatic no cost mode = false`、`Disable debug mode keys = true`，手動指令仍可用。改設定不會重設已開啟的狀態。
- **Super Configurable Pickup Radius 改了範圍沒反應。** 拾取半徑在 `Player.Awake` 套用，要完全重啟遊戲。
- **Nexus 版本與作者 GitHub 不同步。** Torch Light Mod 1.0.2 只在 Nexus，GitHub 仍宣告 1.0.1；`BepInPlugin` 是 1.0.2，`AssemblyVersion` 仍是 1.0.0.0。不要用舊原始碼重建冒充新版。
- **Gale 匯入 `.r2z` 後少了內附 DLL。** 勾選 Import all files 才會複製。
- **按鍵衝突。** AzuCraftyBoxes 的單箱切換與 Infinity Hammer 的排列鍵若都設 RightShift，對著箱子時會一起觸發；ComfortTweaks 清單開關用 Home 會撞到 MovingDay 的高度重設。
- **ExtraSlots。** 特殊格仍有物品時，不要移除模組或縮減格數。1.2.21 修正了舊備份恢復出重複物品的問題。

## PlantEasily 2.3.0：鍵盤沒有右 Ctrl，無法調整種植範圍

依[作者說明](https://thunderstore.io/c/valheim/p/Advize/PlantEasily/)、ModConfig.cs 與 DLL 核對，未實機種植。

- `Controls / KeyboardModifierKey` 預設 RightControl。在遊戲內 Configuration Manager 改成 LeftControl 會即時生效；或退出遊戲後改 `BepInEx/config/advize.PlantEasily.cfg` 的 `[Controls]`。
- 裝備耕耘器並選作物，按住修飾鍵：→／← 增減欄，↑／↓ 增減列。也可直接設 `General / Rows` 與 `Columns`。
- 批次採收是另一個 `KeyboardHarvestModifierKey`（預設 LeftShift），不要誤改。
- 本機改鍵不需要 OP；server 強制同步時另查。

## ServerSideMap 1.3.14：Steam Cloud 世界的共用地圖沒存到

存檔後 `ServerSideMap.SaveWorld+ZnetPatchSaveWorldThread.Postfix` 拋出 DirectoryNotFoundException，因為模組把雲端路徑 `/worlds/<世界>` 當成本機路徑。

已驗證的處理（Valheim 1.0.17）：先備份，登出 → Manage saves → Worlds → 只選該世界 → Move to local → 重新載入再存檔。`worlds_local\` 應出現 `<世界>.mod.serversidemap.explored`。不能判定多人地圖不同步是同一原因。

私人細節：私人庫 `projects/valheim/duo-qol-current-release.md`
