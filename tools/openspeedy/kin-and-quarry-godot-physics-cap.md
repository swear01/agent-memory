---
title: "Godot 遊戲用 OpenSpeedy 加速：物理步數上限、QPC 倒退與驗證（Kin and Quarry）"
scope: tools/openspeedy
status: active
updated: 2026-12-28
---

# Godot 遊戲用 OpenSpeedy 加速：物理步數上限、QPC 倒退與驗證（Kin and Quarry）

Kin and Quarry 使用 Godot 4.5.1。

- **DLL 已載入，10× 卻只像 3–4×。** 用遊戲內倒數比未掛鉤的牆鐘。預設 60 Hz 物理、每幀最多 8 步，補算撞上上限時引擎會截短遊戲時間；10× 需要每牆鐘秒 75 個畫面。[Godot 主迴圈](https://github.com/godotengine/godot/blob/4.5.1-stable/main/main.cpp#L4345-L4378)
- **關 VSync 後 FPS 上限失效。** 舊版 OpenSpeedy 同時加速 QPC 和 sleep，名義 60 FPS 不是真實 60 FPS。軟體幀率限制要依倍率補償，回 1× 時還原。
- **調降物理頻率有副作用。** 倒數變快，碰撞步距也變大。角色在二十多倍曾跳過 Area3D 地面接觸而跌出地圖；傷害計時器和動畫跨 idle／physics 時計，也曾取消尚未命中的攻擊。先驗證真實位置、接觸與傷害，再調每幀步數。
- **從高倍率切回後畫面卡住，或倒數繼續但角色停住。** 舊版切倍率時 QPC 倒退，污染 Godot 已算好的物理時間，GDScript 事後修不了。升級到 3.3.20 整套並重開遊戲。同一壓測下 3.3.19 約 8,043 萬次讀取有 12,434 次倒退，3.3.20 約 1.11 億次為零。[issue #320](https://github.com/game1024/OpenSpeedy/issues/320) · [3.3.20](https://github.com/game1024/OpenSpeedy/releases/tag/3.3.20)
- **升級後遊戲還在用舊 DLL。** 查遊戲程序實際載入的 DLL 路徑。多套 OpenSpeedy 共用設定、名稱登錄和 bridge pipe，只留一套執行。新 bridge 需要 `SP_GetHookFailures`，不能混用 3.3.8 的 DLL。WinGet 的 3.3.20 是 portable zip，要原位更新 MSI 安裝得用官方簽署的 MSI。

## 高倍率修改的驗收
- 倒數、FPS 和總產量達標，仍可能少打、少領。用同一份存檔配對，比較牆鐘、實際命中的攻擊數和各種材料入帳，並重複數次。

私人細節：用 `qmd.sh --private` 搜尋「OpenSpeedy 高倍率原型」。
