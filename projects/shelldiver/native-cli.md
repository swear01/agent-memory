---
title: Shelldiver 原生 CLI 的啟動、輸入、倍率與存檔操作
scope: projects/shelldiver
status: active
updated: 2026-12-22
---

# Shelldiver 原生 CLI 操作

## 啟動與 DLL

- 橋接 DLL 啟動時發生存取違規或找不到入口：已驗證 Steam build 23898569（v1.0.2.300.020，GameMaker YYC）可載入 YYToolkit 5.0.0c。發行 DLL 需要 `YYTK_ZeusMain`，用上游 `experimental` 的 `d5cc0078bfbfd5907884ad3fe0b3c6cbaa1c3f54` 標頭和 `NDEBUG` 編譯 Release。
- Aurie 2.0.2 搭配 YYToolkit 4.0.1 在此 build 會崩，不要用。
- 核對房間與資產用 `data.win`，玩法程式在 YYC 執行檔。

## 輸入

- 背景操作會送按鍵到桌面：`keyboard_key_press()` 在 Windows 可能送到其他程式。
- 標題畫面等 Enter 提示，之後用該 PID 的原生遊戲輸入。
- 操作角色時，在 `o_input` 的 Begin Step 原生更新後套用脈衝，以後續角色事件確認位移。
- 全程保持使用者目前的視窗與游標。見[遊戲操作偏好](../../global/preferences/gameplay-automation.md)。

## 命令回覆與原生幀停止

- CLI 命令已回覆、原生幀卻停止：若 Windows 視窗也無回應，核對該遊戲的 Aurie Framework Log 是否顯示 Select。
- 實測停用 OpenSpeedy 仍會停幀。
- 確認主控台只附著到目標遊戲與檢查程序後，關閉該主控台的 QuickEdit、解除選取，再看同一 PID 的原生幀與存檔是否續進。
- 若遊戲幀續進但回覆檔替換失敗：先持有單一控制鎖並確認無排隊命令，再清除上一筆已完成的舊回覆。

## 倍率與計時

- 升高倍率後完成時間反而變慢時，先讓同一 PID 載入 `speedpatch64.dll`，再設倍率並啟用，讀回 DLL 路徑、啟用位元與共享倍率。900m 結果頁同一 PID 以 25→40→40→25× 測得約 110→101 原生步／牆鐘秒。
- 用外部秒錶比同場景的原生步速，並以含出航、結算、升級與落盤的整批耗時為準。
- 倍率與目標 FPS 可讀回，但原生步速仍可能低。用同 PID、同場景的原生 Step／牆鐘與實際入帳調倍率。提高 FPS 與切視窗都沒有明顯改善。
- OpenSpeedy 3.3.20 的 25× 會把 `Sleep(10)` 截成 `Sleep(0)`；Aurie 常駐等待 thread 曾占滿一個邏輯核心。同場 1100m 比較 4× 比 25×／8× 快，目前暫用 4×；25× 的實戰落差尚未修復。
- 把顯示更新率或要求值當成已達倍速是錯的。用 `game_set_speed` 設引擎目標，以 `display_set_timing_method` 選原生排程；原生時間方法、作業系統計時解析度、螢幕 Hz 與引擎實際完整 Step 各自核對。
- 此遊戲的 10 倍目標為約 600 完整 Step／秒，尚待達成。

## 橋接升級與存檔

- 橋接升級要重啟遊戲。
- 先在結算後的島上讀回原版等級和背包，備份原生存檔並核對摘要。
- 重啟後用新 PID 重讀同一原版存檔再出航。
- 原版 `Game.json` 是十六進位文字，解碼後略過 16 bytes 再解析 UTF-8 JSON。
- 先留存檔副本再改動。

## 技能樹關閉後的粒子

- 技能樹關閉後水下仍有大量技能粒子：原版 `o_upgrade_area` 直接建立 `ps_skill_can_buy`（PSYS28），停用自動畫圖後仍會自動更新。
- 房間離開的 CleanUp 只釋放技能 UI 表面，重建節點時會失去舊粒子系統的控制代號。
- 原版 Save and Exit 返回同一程序的標題畫面。
- 原版重設只清理登記在 `part_system_holders` 的系統，PSYS28 走直接建立路徑，不會被清掉。
- 驗證效能修復時，用同程序、同交戰區的粒子數與完整原版 Step 比較。
