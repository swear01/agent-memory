---
title: 用 CDP 自動操作 Apache Guacamole：搶焦點、斷線後指令遺失與上傳檔案
scope: tools/browser
status: active
updated: 2026-12-28
tags: [guacamole, cdp, remote-desktop, upload, sftp, automation]
---

# 用 CDP 自動操作 Apache Guacamole

## 輸入

- **每次輸入前先截圖，確認前景是終端。** 遠端鎖屏時，整行指令會進到密碼欄被當成錯誤密碼送出；這個錯在同一個工作裡重複了好幾次。
- **瀏覽器視窗一直跳到最前面。** 腳本在每次打字前先把分頁切到前景。拿掉這一步，直接對隱藏的分頁送鍵盤、滑鼠、截圖和檔案選取；實測隱藏 9 分鐘和斷線重登之後都正常。（捲動一般網頁時可能相反，見 [CDP 輸入沒反應](../brave/cdp-remote-control.md)。）

## 斷線

- 閒置會斷線，每分鐘做一次輕量互動。
- **重連後送出的啟動指令不見了。** 重新登入後沒有終端機，按鍵沒有接收者，外面看起來卻像已送出。先在遠端放一支等待程式：看到檔案與雜湊檔後自己核對並啟動，只啟動一次、有截止時間。遠端工作獨立於桌面執行。

## 傳檔

- 有 SFTP 檔案裝置時，在頁面內呼叫 Guacamole 自己的上傳函式最快；其次是攔截上傳按鈕的 file input。合成的拖放事件曾讓伺服器回內部錯誤。
- 用 base64 逐字打進終端是最後手段：34 KB 約 3 分鐘，斷線時不報錯。分段打。
- 執行前比對兩端雜湊；上傳失敗可能只留下 0 byte 檔。
- 上傳正常不代表能下載，站方可能擋掉。規劃「遠端跑、取回本機驗證」前先用小檔試。

其他症狀見 [Guacamole 797、VPN 時通時斷](guacamole-remote-desktop-pitfalls.md)。

私人細節：用 `qmd.sh --private` 搜尋「guacamole cdp automation」。
