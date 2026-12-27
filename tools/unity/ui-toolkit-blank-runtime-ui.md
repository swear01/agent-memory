---
title: "Unity UI Toolkit：接上 PanelSettings 後仍空白（USS 沒套用、No Font Asset）、render_ui 回空白圖、逐幀動畫測試不穩"
scope: tools/unity
status: active
updated: 2026-12-28
tags: [unity, ui-toolkit, uidocument, panelsettings, uss, playmode-test]
---

## 執行時看不到

Unity 6000.3 實際修好一次。`UIDocument` 已指定 `PanelSettings` 後再查：

1. **仍像空白。** 看 visual tree 的 resolved style：字級 14、黑字、沒有背景色，代表 USS 沒套用。把 UXML 裡 `project://database/...` 的樣式網址改成同資料夾相對路徑（如 `MainMenu.uss`）才生效；換標籤寫法或搬到 root 元素內都沒用。
2. **文字不見，或 console 出現 `No Font Asset`。** 建立 `PanelTextSettings` 與字型 asset，接到 `PanelSettings`。中文要用含中文字的字型。

驗證：MCP 的 `render_ui` 在 domain reload 後可能回空白透明圖，不能拿來判定。進 Play 後截 Game View。截圖工具若設過 render texture，確認 `PanelSettings` 的 `m_TargetTexture` 仍是空的，否則畫面不會輸出到螢幕。

## 測試

- **物理時間到了，畫面還沒完成。** `Time.fixedTime` 到點只證明固定步進走完，淡入淡出、縮小銷毀可能還在進行。用固定步進推進玩法，再以 realtime deadline 等待畫面狀態或物件真的消失。
