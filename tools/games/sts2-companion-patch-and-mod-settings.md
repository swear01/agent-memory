---
title: Slay the Spire 2：改別人的模組用補丁不必 fork、多人選牌數據、不開遊戲就驗證模組
scope: tools/games
status: active
updated: 2026-12-28
tags: [sts2, mod, harmony, companion-patch, spire-codex]
---

相關：[AI 選牌建議與存檔槽位](sts2-ai-advisor-and-save-slots.md) · [模組排查、開關與訂閱](sts2-mod-diagnosis-macos.md)

## 改別人的模組：做補丁，不必 fork

《AI 決策學習》的介面和數據用另一個模組以 Harmony 修改（清單的 `dependencies` 列出原模組），原模組照常走工坊更新。啟動時先找齊要掛的方法，缺一個就整個停用。只有要改模型或推理本身才考慮 fork。

範例補丁的 ID 是 `AdvisorSkin`。載入成功時 `godot.log` 有 `[AdvisorSkin] Ready`；原模組改版對不上時是 `[AdvisorSkin] Disabled`。

原始碼在 [sts2-advisor-skin/](sts2-advisor-skin/)，不含數據和編譯結果。重製（Windows Git Bash，需要 .NET SDK、Python，並訂閱原模組和 BaseLib）：

```bash
export GAME="<Slay the Spire 2 遊戲資料夾>"
python -X utf8 tools/update_data.py v0.115.0 data   # 換成當前遊戲版本，下載約 300 MB，不留原始對局
bash test/run.sh                                    # 編譯並測試，全部應為 PASS
```

遊戲關閉時把 `dist/AdvisorSkin` 複製到遊戲的 `mods/`，再用 `tools/enable_mod.py <settings.save>` 打開開關。換遊戲版本時，同時改測試裡的版本號和 `AlphaDefectAdvisor-<版本>.dll` 檔名。

## 多人選牌數據

Spire Codex 按遊戲版本公開整包對局：先讀 `https://spire-codex.com/api/exports/runs/manifest`，再串流該版本的 `.jsonl.gz`。每局有版本、進階、模式和玩家名單，可自行按人數統計抓取率與勝率。同一局可能由多人上傳，要去重。3 人、4 人局樣本少，太少的牌不要顯示百分比。

## 不開遊戲就驗證模組

用遊戲 `data_sts2_*` 裡的 DLL 編譯和測試。遊戲附的 Harmony 不支援 .NET 10，測試程式要跑在遊戲自帶的 .NET 9 執行檔上。測試時真的套用每個 patch，再對全部方法呼叫 `RuntimeHelpers.PrepareMethod`，缺少的遊戲介面會直接報錯。這驗證不了畫面和連線。

私人細節：用 `qmd.sh --private` 搜尋「STS2 模組 偏好」
