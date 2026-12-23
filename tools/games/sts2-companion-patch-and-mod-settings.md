---
title: "Slay the Spire 2 自製補丁模組、模組開關與工坊訂閱的操作方法"
scope: tools/games
status: active
updated: 2026-12-24
---

# Slay the Spire 2 自製補丁模組、模組開關與工坊訂閱的操作方法

相關：[AI 選牌建議與存檔槽位](sts2-ai-advisor-and-save-slots.md) · [模組排查](sts2-mod-diagnosis-macos.md)

## 改模組開關

遊戲正常退出時會重寫 `settings.save`（`godot.log` 依序出現 `NGame.Quit called`、`Wrote … settings.save`）。等遊戲程式結束後再改，先備份。`mod_settings.mod_list` 每筆有 `id`、`is_enabled`、`source`（`steam_workshop` 或 `mods_directory`），另有總開關 `mods_enabled`。

同一模組在 `mods/` 和工坊各有一份時，曾載入的是 `mods/` 那份。改用訂閱版：比對兩份的 DLL，把本機那份移到 `mods/` 外面，再把 `source` 改成 `steam_workshop`。重開後在 `godot.log` 的 `Loading assembly DLL` 核對實際路徑。

## 改別人的模組：做補丁，不必 fork

要改《AI 決策學習》的介面或數據時，另做一個模組，在清單的 `dependencies` 列出原模組，用 Harmony 掛上去，原模組就能繼續走工坊更新。啟動時先找齊所有要掛的方法再套用，缺一個就整個停用。只有要改模型或推理本身才考慮 fork。

使用者的補丁 ID 是 `AdvisorSkin`。載入成功時 `godot.log` 有 `[AdvisorSkin] Ready`；原模組改版對不上時是 `[AdvisorSkin] Disabled`。

原始碼在 [sts2-advisor-skin/](sts2-advisor-skin/)，不含數據和編譯結果。重製（Windows Git Bash，需要 .NET SDK、Python，並訂閱原模組和 BaseLib）：

```bash
export GAME="<Slay the Spire 2 遊戲資料夾>"
python -X utf8 tools/update_data.py v0.115.0 data   # 換成當前遊戲版本，下載約 300 MB，不留原始對局
bash test/run.sh                                    # 編譯並測試，全部應為 PASS
```

遊戲關閉時把 `dist/AdvisorSkin` 複製到遊戲的 `mods/`，再用 `tools/enable_mod.py <settings.save>` 打開開關。換遊戲版本時，同時改測試裡的版本號和 `AlphaDefectAdvisor-<版本>.dll` 檔名。

使用者要的介面：只留會變動的文字（名稱、機率條、百分比），背景偏透明，數據用當前遊戲版本的多人局。

## 多人選牌數據

Spire Codex 按遊戲版本公開整包對局：先讀 `https://spire-codex.com/api/exports/runs/manifest`，再串流該版本的 `.jsonl.gz`。每局有版本、進階、模式和玩家名單，可自行按人數統計抓取率與勝率。同一局可能由多人上傳，要去重。3 人、4 人局樣本少，太少的牌不要顯示百分比。

## 不開遊戲就驗證模組

用遊戲 `data_sts2_*` 裡的 DLL 編譯和測試。遊戲附的 Harmony 不支援 .NET 10，測試程式要跑在遊戲自帶的 .NET 9 執行檔上。測試時真的套用每個 patch，再對全部方法呼叫 `RuntimeHelpers.PrepareMethod`，缺少的遊戲介面會直接報錯。這驗證不了畫面和連線。

## 在 Windows 的 Steam 訂閱

用 `steam://url/CommunityFilePage/<id>` 開頁面。視窗屬於 `steamwebhelper.exe`，授權要給它。Steam 在背景時網頁全黑，按「Subscribe」需要全螢幕控制。成功時按鈕變成「Unsubscribe」，再確認 `workshop/content/2868840/<id>/` 有檔案。

## Who Carried 的按鍵

Who Carried（工坊 3802205096，原作者 `huntlol-dev`；GitHub 上另有別人的舊副本）預設 F8，和《AI 決策學習》的戰鬥接管鍵相同。遊戲關閉時在遊戲資料夾的 `WhoCarried/settings.json` 寫 `{"hotkey":"F6"}`。RitsuLib 用了 Ctrl+Shift+F9、F10、F11。
