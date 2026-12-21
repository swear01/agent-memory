---
title: "Hexapharma 存檔與新遊戲入口：驗證的邊界"
scope: projects/hexapharma
status: active
updated: 2026-12-22
---

## Save 的局部一致性驗證不是防篡改保證

- deserialize 會接受降低 cost／progress 的存檔，也會接受複製有效庫存後換 ID 的存檔。schema、範圍與唯一性檢查沒有驗證生產 provenance。
- 文件要依實際保證收窄。若要拒絕這類偽造，須另外證明完整的來源／replay 契約；不能靠非負數與 ID 唯一性宣稱 tamper-proof。
- 未 tracked baseline、跨 level sold、UI 揭露等問題各自獨立，不要合併成同一個存檔根因。
- 尚無修復後的驗證。

## 開發用 seed query 不能代替玩家的新遊戲入口

- seed 只來自開發 query 與預設固定值；正常 HUD 沒有建立另一個 seed 的動作，所以跨存檔重玩的目標只能靠開發網址操作。
- 驗證時要走玩家從正常入口建立、保存、載入不同遊戲的完整流程。不要因為引擎支援多 seed，就視為玩家可達。
- Playwright 證據只涵蓋 viewport 幾何；修復後的新局流程尚未通過。
