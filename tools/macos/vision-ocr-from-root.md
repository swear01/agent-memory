---
title: "macOS Vision OCR：登入畫面沒有 Password 字樣而誤判、root helper 逾時、CDP 截圖分段"
scope: tools/macos
status: active
updated: 2026-12-28
tags: [macos, vision, ocr, root, launchd, lock-screen, terminal]
---

# macOS Vision OCR

- **root helper 執行就逾時。** 只把 UID 換成桌面使用者仍然失敗；還要同時切進該使用者的 launchd context，通常是 `launchctl asuser <uid> sudo -u <user> ...`（指令未驗證）。
- **鎖定畫面一直判定成「不是鎖定畫面」。** 有些登入畫面的密碼欄沒有「Password」字樣。改用帳號、主機名稱加上 Cancel／Unlock 按鈕一起定位。判定失敗時不送任何按鍵，避免把密碼打進別的視窗。
- 用 CDP 取大張截圖時，WebSocket 訊息可能分段，要先重組再解析；縮放過的畫面要換算點擊座標。
- `supportedComputeStageDevices` 只代表可選裝置；`computeDevice(for:)` 回 `nil` 不代表實際用了哪種硬體。
- 只裁需要的區域在記憶體內辨識，不存截圖、不回傳認證內容。
- 遠端 shell 是 tcsh 時，Bash 語法與 `>file 2>&1` 要包在 `bash -c '...'`。
