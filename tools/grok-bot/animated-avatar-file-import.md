---
title: Grok Bot GIF 頭像的匯入與 Mac 播放驗證
scope: tools/grok-bot
status: verified
created: 2026-10-09
updated: 2026-12-22
tags: [grok-bot, gif, avatar, macos]
---

# Grok Bot GIF 頭像的匯入與驗證

## 匯入與驗證

1. 先完成循環 GIF。遇到 `The image must be non-empty and at most 5 MB.` 時，以小於 5,000,000 bytes 為保守目標，輸出後再實際解碼檢查。直接提供 Mac 檔案路徑曾回 `Could not read`。
2. 請目標 Bot 將原 GIF 原封不動複製到它的雲端 `/workspace`，再用內建的檔案路徑功能設成自己的頭像。在 0.68.1、0.78.1 Mac App 驗證過播放；其他平台與工作狀態切換未驗證。
3. 核對目標的 live avatarVersion 與 Mac `roster-avatars` 快取的完整 SHA-256，並解碼檢查 format、畫格、時長與循環。快取可能晚於 Bot 回覆出現。保存檔可能叫 `avatar.png`，內容仍是 `GIF89a`。
4. 用實際 App 側欄連續取樣，至少覆蓋最長循環。單張截圖、工具成功、快取一致及 headless 瀏覽器播放各有自己的證據範圍，不能互相代替。

桌面裁切編輯器在 Mac 0.68.1 以 256×256 canvas 的 `toDataURL("image/png")` 經 `setAgentAvatarBytes` 保存。貼上 GIF 可顯示候選，但無法避開該裁切入口的 PNG 轉檔。

## 建立 Bot 與送出的 UI 操作

- 症狀：`grok-bot-cli` 0.12.4 的 `doctor` 曾找不到 `gateway-descriptor.json`。
- App 已登入、CLI 已安裝，不代表 gateway session 可用。
- 原生介面可建立 Bot 並交接摘要及教材。Bot 自述的雲端 hash 不能代替獨立讀回。
- AXPress 或 `NSRunningApplication.activate` 回報成功後，仍要讀回實際視窗。啟用後保留 run loop，確認新前景與角色名稱。
- 在同一程序檢查前景 App、精確角色標題及空白輸入框，輸入後再查一次才送出。若 OCR 把聊天文字連到標題，縮小標題區域；不要改用任意子字串命中。
- 更新時可比對其他角色的 version/hash，確認操作只落在目標。

## 相關筆記

- 角色與動畫設計：[avatar-animation-design.md](avatar-animation-design.md)
- 生成管線：[nano-banana-avatar-generation.md](nano-banana-avatar-generation.md)
- 原圖封存：[sprite-sheet-archive-jxl.md](sprite-sheet-archive-jxl.md)
- 本機連線排查：[local-exec-daemon-connection.md](local-exec-daemon-connection.md)
