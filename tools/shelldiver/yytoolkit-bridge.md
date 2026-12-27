---
title: Shelldiver（GameMaker YYC）用 YYToolkit 橋接：啟動、輸入、倍率與存檔
scope: tools/shelldiver
status: active
updated: 2026-12-28
tags: [gamemaker, yytoolkit, aurie, openspeedy, save-file]
---

# Shelldiver 用 YYToolkit 橋接

以 Steam build 23898569（v1.0.2.300.020，GameMaker YYC）驗證。

## 啟動與 DLL

- 橋接 DLL 啟動時發生存取違規或找不到入口：此 build 可載入 YYToolkit 5.0.0c。發行 DLL 需要 `YYTK_ZeusMain`，用上游 `experimental` 的 `d5cc0078bfbfd5907884ad3fe0b3c6cbaa1c3f54` 標頭和 `NDEBUG` 編譯 Release。
- Aurie 2.0.2 搭配 YYToolkit 4.0.1 在此 build 會崩，不要用。
- 房間與資產查 `data.win`，玩法程式在 YYC 執行檔。

## 輸入

- `keyboard_key_press()` 在 Windows 可能把按鍵送到其他程式。改在 `o_input` 的 Begin Step 原生更新後套用脈衝，並以後續角色事件確認位移。

## 命令有回覆、原生幀卻停止

- Windows 視窗也無回應時，看該遊戲的 Aurie Framework Log 主控台是否顯示 Select（選取狀態）。停用 OpenSpeedy 也不會恢復。
- 確認主控台只附著到目標遊戲後，關閉它的 QuickEdit、解除選取，再看同一 PID 的原生幀是否續進。
- 幀有續進但回覆檔替換失敗：確認沒有排隊命令，再清除上一筆已完成的舊回覆。

## 倍率與計時

- 設倍率前先讓同一 PID 載入 `speedpatch64.dll`，再設倍率並啟用，讀回 DLL 路徑、啟用位元與共享倍率。
- 要求值、顯示更新率都不是實際倍速。用外部秒錶量同場景的完整原生 Step。提高 FPS 與切視窗都沒有明顯改善。
- 高倍率可能更慢：OpenSpeedy 3.3.20 的 25× 會把 `Sleep(10)` 截成 `Sleep(0)`，Aurie 常駐等待 thread 占滿一個邏輯核心。同場景比較時 4× 比 8×、25× 快。
- 改引擎目標用 `game_set_speed`，原生排程用 `display_set_timing_method`。

## 存檔

- `Game.json` 是十六進位文字，解碼後略過 16 bytes 再解析 UTF-8 JSON。
- 改動前先留存檔副本。橋接升級要重啟遊戲；在結算後的島上存檔，重啟後用新 PID 重讀同一存檔。

## 關閉技能樹後水下仍有大量粒子

- 原版 `o_upgrade_area` 直接建立 `ps_skill_can_buy`（PSYS28），停用自動畫圖後仍會自動更新。
- 房間離開的 CleanUp 只釋放技能 UI 表面，重建節點時失去舊粒子系統的控制代號。原版重設只清理登記在 `part_system_holders` 的系統，清不到 PSYS28。
- 驗證修復時，用同程序、同交戰區的粒子數與完整原版 Step 比較。

遊戲規則與數值見 [遊戲機制](game-mechanics.md)。

私人細節：用 `qmd.sh --private` 搜尋「Shelldiver 原生 CLI」。
