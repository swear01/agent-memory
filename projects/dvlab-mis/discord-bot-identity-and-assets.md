---
title: DVLab Discord Bot 識別設定與資產規範
scope: projects/dvlab-mis
project: dvlab-mis
tags: [discord, bot, assets, branding, browser-automation]
status: active
created: 2026-09-18
updated: 2026-12-22
---

# DVLab Discord Bot 識別設定與資產規範

## 應用程式資訊

- 應用程式識別碼（Application ID）：`1550481869618024468`
- 名稱：`DVLAB Bot`
- 用途：臺大電機 DVLab（設計驗證實驗室）內部專用機器人。目前線上用途為 Vault Hunters Minecraft 狀態（presence 與 slash `/status`、`/players`、`/ip`，部署於 zeus）。原規劃的 EDA／MIS 查詢仍可擴充，但尚未實作。
- 服務條款（TOS）與隱私權政策（Privacy Policy）均指向 `https://dvlab.ee.ntu.edu.tw/`。
- 標籤（Tags，上限 5 個）：`internal`、`DVLAB`、`NTU`、`eda`、`tools`。

## 視覺資產規範

### App Icon / Bot Avatar
- 規格：1024×1024，比例 1:1（PNG / JPG / WEBP）。
- Discord 在個人名片、伺服器成員名單與訊息中皆以圓形裁切頭像。
- 官方標誌（晶片、放大鏡與 Bug 晶片檢視圖騰）必須居中，不透明圖元半徑控制在畫布的 76% 內，確保圓形裁切時邊緣零截斷（zero-clip margin）。

### Bot Banner（個人資料橫幅）
- 設定入口：Discord Developer Portal 的 `Bot` 分頁。
- 規格：最小 680×240，標準比例 **17:6**（約 2.833:1）。建議 3 倍高解析度 `2040×720`。
- 遮擋：個人名片會在橫幅左下方覆蓋圓形頭像（約佔左側寬度 25%、底部高度 40%）。
- 排版：主要品牌標誌、文字標題（`Design Verification Lab`）與研究領域標籤配置於中段偏右或右側，左側保留純色或抽象背景紋理，避免與頭像衝突。

## 瀏覽器自動化填寫要點

- React 控制元件：直接寫入 `input.value` 無法觸發 React 狀態變更。需使用對應 prototype 的 value setter 呼叫，並派發 `input` 與 `change`（bubbles）事件。
- 標籤 Chip 輸入：用 `document.execCommand('insertText', false, tag)` 填入文字後，派發 keyCode 13（Enter）的 `keydown` 事件以建立標籤 chip。
- 圖片上傳：將圖片 Blob 注入 `input[type=file]` 並觸發 `change` 後，Discord 會彈出裁切對話框（`[role=dialog]`）。必須程式點擊對話框內的 `Apply` 按鈕，才會寫入待儲存狀態並顯示底部的 `Save Changes` 列。
