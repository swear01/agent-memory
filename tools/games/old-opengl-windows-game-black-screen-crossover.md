---
title: 舊 OpenGL Windows 遊戲在 CrossOver（Apple Silicon）黑屏有聲、雜音與卡頓：成因與補丁方法
scope: tools/games
status: active
updated: 2026-12-28
tags: [crossover, wine, opengl, apple-silicon, rosetta, x87, cg, fmod]
---

實例與可用的補丁見 [ibb & obb](ibb-and-obb-crossover.md)。這裡只記可套到其他舊遊戲的判斷。

## 載入畫面正常，進選單後黑屏但有聲音

- 沒有用的嘗試：關 Steam overlay、視窗模式、關 antialiasing、關 MSync。遊戲走 OpenGL 時，D3DMetal 和 DXVK 也沒有作用。
- 啟動紀錄列出的「不支援的擴充功能」是誤導。要錄實際的繪圖指令，找第一個出錯的呼叫。
- 判定的原因：遊戲刪除一批 buffer 後重複使用同一個編號，Apple 的 OpenGL 驅動讀到錯的內容，那次繪圖出錯，之後建立 shader 幾乎全部失敗。遊戲送出的資料是正常的，所以「過濾壞索引」無效。
- 有效做法：在遊戲資料夾放代理 `opengl32.dll`，自己保留一份索引資料，繪圖時直接交給驅動，不讓它讀那個 buffer。
- 檢查：驅動錯誤變成 0，建立 shader 由不斷失敗變成十幾次全成功；再由人看畫面。

## 音樂斷續、CPU 高

- 舊的 32 位元程式常用 x87 浮點，在 Apple 晶片上轉譯後極慢。取樣看到音效或數學函式佔滿執行緒時，把最熱的少數函式改寫成 SSE2，比調設定有效（音效處理 7.1 → 0.6 秒）。
- 改寫後用隨機輸入和原函式逐位元比對。不符時也要查測試資料：有的迴圈會讀到陣列前一格。

## 關卡中偶爾頓一下：重複編譯 shader

- 走不通：用 API 複製 program（內部仍會重新編譯）；把編譯成品存起來再載入（貼圖和背景會畫錯）；放寬比對條件。
- 可行：遊戲要丟掉「從未用來畫圖」的 program 時先留著，下次要同樣內容就直接給它原本那一個。

## CrossOver 自己打不開

Dock 有圖示但沒有視窗時，先取樣主執行緒。CrossOver 26.3 曾在載入視窗和背景更新圖示之間互相等待，再等也不會好。點 Dock 圖示只會切回卡住的那一個，要強制結束後重開。
