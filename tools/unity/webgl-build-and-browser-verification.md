---
title: Unity WebGL 建置與瀏覽器驗證：輸出消失、FileSystem_Sync 警告與假失敗
scope: tools/unity
status: active
updated: 2026-12-28
tags: [Unity, WebGL, Unity-CLI, Pipeline, CI, Playwright, PlayerPrefs]
---

以 Editor 6000.4.7f1／Unity CLI 1.0.0-beta.13／Pipeline 0.8.0-exp.1 實測。

## 建置與發布

- **CI 的建置輸出在 Editor 結束後不見。** Unity 退出會清 `Temp`，輸出改放 `TestResults/` 之類的目錄。
- **線上標的是新 commit，內容卻是舊 build。** 建置腳本中止，輸出目錄還留著上次的 build，部署指令照樣帶新 commit hash 上傳。部署前確認建置腳本 exit 0、最後有成功訊息；建置前先清掉輸出目錄更保險（未驗證）。
- **player build 成功，腳本卻判失敗。** Pipeline 的 `/api/exec` 主執行緒逾時會寫進 Console，被「Console 無錯誤」的檢查當成遊戲錯誤。是 Pipeline 逾時就重跑一次；建置期間不要對同一個 Editor 送任何 Pipeline 指令。
- **Hosted CI 綠了，卻沒有 Unity build。** 建置若靠自架的 GUI runner 和 repository variable 開關，沒設好時 job 會被略過。
- **CI 找不到瀏覽器，但安裝步驟是綠的。** `playwright install --no-shell` 會跳過 headless shell，而 `chromium.launch()` 預設的 headless 正是用它。只跑預設 headless 就用 `--only-shell`。

## 輸入與畫面

- **剛開的網頁，第一下點擊只讓按鈕亮起，第二下才打開。** `Run In Background` 關著時，網頁取得焦點的瞬間 Input System 會重設滑鼠。把 `ProjectSettings.asset` 的 `runInBackground` 設為 1；失焦要暫停就在遊戲裡處理。重現條件是載入後 `document.hasFocus()` 為 false；headless Playwright 重現不出來，它通過不算證據。驗證流程結尾若把它設回 false，會蓋掉修正。
- **瀏覽器面板被隱藏時結果不算數**，頁面會被降速，Unity 幾乎不前進。
- **鍵盤路線在瀏覽器裡走過頭，Editor 卻通過。** 截圖耗時會拉長按住方向鍵的時間。路線重播改用受控的瀏覽器時間，並依畫面落點收鍵；設定、縮放、全螢幕仍用真實時間測。
- **loader 完成，但畫面或按鍵失效。** Playwright 用 `channel: chromium`，等到真正的像素再送操作。像素比對用小容差；慢機器先隔離有問題的場景，不要放寬遊戲本身的判定。
- HTTP 304／`ERR_ABORTED` 只有能和 UnityCache 成功的 revalidation 一對一對上時，才能排除。

## 儲存

- **重新載入後草稿讀得到，卻有 `JS_FileSystem_Sync` 警告。** 在 `createUnityInstance` 設 `autoSyncPersistentDataPath: true`，再測真實 reload。`PlayerPrefs.Save()` 手動同步會觸發警告。

`shader is null`、pointer lock 與 WebGPU 見 [執行時錯誤](webgl-browser-runtime-errors.md)。體積與 smoke 測試見 [縮小體積與載入測試](webgl-build-size-and-smoke-tests.md)。

私人細節：用 `qmd.sh --private` 搜尋「Web 建置 發布入口 定版」。
