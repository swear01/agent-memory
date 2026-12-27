---
title: "Unity Tilemap：碰撞佔滿整格、陷阱沒效果、批次換 tile 漏掉、Tile Palette 是空的"
scope: tools/unity
status: active
updated: 2026-12-28
tags: [unity, tilemap, CompositeCollider2D, tile-palette]
---

## 顯示與碰撞

- **tile 顯示得很小。** 內建的 `UISprite` 只有 0.16×0.16。用範圍剛好 1×1 的 sprite。
- **畫面是薄片，碰撞卻佔滿整格。** `Tile.ColliderType.Grid` 不管 tile 的 transform 縮放，永遠是整格。要改 collider，或改佔用的格子。
- **陷阱 tile 碰得到卻沒有效果。** 該層還要掛陷阱元件；玩家可能一開始就在 trigger 裡，`OnTriggerStay2D` 也要處理。記錄「安全位置」的程式要排除陷阱 trigger。

## 批次改圖層或換 tile

- 遷移後逐層核對 tile 是否指向新的 `.asset`。只處理改名的圖層時，新舊同名的那層會留著舊的場景內嵌 tile。
- **先轉換場景，再刪 tile asset。** 先刪會讓場景裡的標記失效，轉換程式找不到東西可轉。
- 合併圖層後，寫死 composite path 數的測試會失敗。改測「存檔的 path 數等於重新產生後的 path 數」。

## Physics Shape 與 Tile Palette

- Unity 6 的 `SpriteRect` 沒有 `SetPhysicsShape`，用 `ISpritePhysicsOutlineDataProvider.SetOutlines()`。
- **Tile Palette 是空的。** `ScriptableObject.CreateInstance<Tile>()` 產生的 tile 只內嵌在場景裡。存成 `.asset`，再用 `GridPaletteUtility` 建 palette。
- 自訂 asmdef 出現 `CS0234`（`UnityEditor.U2D.Sprites` 或 `UnityEditor.Tilemaps` 不存在）時，加 `Unity.2D.Sprite.Editor`、`Unity.2D.Tilemap.Editor` 參照。

私人細節：用 `qmd.sh --private` 搜尋「Tilemap」。
