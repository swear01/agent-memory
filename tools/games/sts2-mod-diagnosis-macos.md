---
title: Slay the Spire 2 模組排查：開局卡在 Neow、MissingMethodException、開關模組與工坊訂閱
scope: tools/games
status: active
updated: 2026-12-28
tags: [sts2, mod, godot, settings.save, steam-workshop]
---

## 卡關或功能沒反應：先看 godot.log

- macOS 在 `~/Library/Application Support/SlayTheSpire2/logs/godot.log`。搜 `Exception`，stack trace 裡的 patch 類別直接指出是哪個模組。
- 實例：開局卡在 Neow 無法對話。久未更新的 Spirebird Stats（Workshop 3747979993）patch 了遊戲已移除的 `HoverTip.set_Id`，`System.MissingMethodException` 讓 `Neow.GenerateInitialOptions()` 失敗。
- 模組顯示初始化完成，功能仍可能關閉。要搜尋功能本身的狀態，實例見 [AI 選牌建議](sts2-ai-advisor-and-save-slots.md)。

## 改模組開關

- 遊戲正常退出時會重寫設定，要等它結束、備份後再改。macOS 在 `~/Library/Application Support/SlayTheSpire2/steam/<steamid>/settings.save`。
- `mod_settings.mod_list` 每筆有 `id`、`is_enabled`、`source`（`steam_workshop` 或 `mods_directory`），另有總開關 `mods_enabled`。
- 同一模組在 `mods/` 和工坊各有一份時只載入一份，兩邊都曾被選中，以 `godot.log` 的 `Loading assembly DLL` 路徑為準。改用訂閱版：比對兩份 DLL，把本機那份移到 `mods/` 外面，再把 `source` 改成 `steam_workshop`。
- macOS 路徑：工坊在 `~/Library/Application Support/Steam/steamapps/workshop/content/2868840/<id>/`，本機模組在 `SlayTheSpire2.app/Contents/MacOS/mods/`。

## 訂閱與查詢工坊

- **macOS：** Steam 視窗無法用 computer-use 控制。用內建瀏覽器登入 steamcommunity.com 操作，`#SubscribeItemBtn` 有 `toggled` class 表示已訂閱，Steam 會自動下載或刪除檔案。
- **Windows：** 用 `steam://url/CommunityFilePage/<id>` 開頁面，授權給 `steamwebhelper.exe`。Steam 在背景時網頁全黑，按「Subscribe」需要全螢幕控制。成功時按鈕變成「Unsubscribe」，再確認 `workshop/content/2868840/<id>/` 有檔案。
- 訂閱數用公開 API `ISteamRemoteStorage/GetPublishedFileDetails/v1/`（POST `itemcount`、`publishedfileids[i]`）；抓網頁容易 429。

## 按鍵與功能重疊

- Who Carried（工坊 3802205096，原作者 `huntlol-dev`；GitHub 上另有別人的舊副本）預設 F8，和《AI 決策學習》的戰鬥接管鍵相同。遊戲關閉時在遊戲資料夾的 `WhoCarried/settings.json` 寫 `{"hotkey":"F6"}`。RitsuLib 用了 Ctrl+Shift+F9、F10、F11。
- 勝率統計可用 Spire Codex（工坊 3747536911），未登入時 `upload=False`。附帶的 damage meter 預設開，會與其他傷害統計重疊，在 BaseLib 模組設定關。

相關：[自製補丁](sts2-companion-patch-and-mod-settings.md) · [寫模組的陷阱](sts2-mod-authoring-pitfalls.md) · [實機測試與上架](sts2-mod-live-test-and-workshop-upload.md)
