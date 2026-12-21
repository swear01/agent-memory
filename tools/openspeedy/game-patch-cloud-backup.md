---
title: 遊戲補丁雲端備份：SomethingWouldDisappear / Game Patches
scope: tools/openspeedy
status: active
updated: 2026-12-22
---

## 保存位置與偏好

使用者要求把遊戲補丁保存到自己的 Google Drive，並指定放在 `SomethingWouldDisappear` 底下。後續遊戲補丁備份沿用此位置。

- [Game Patches 資料夾](https://drive.google.com/drive/folders/1zi-3uqNduhSH0KcX_Hiz-_T8-GP7ZjFv)
- 上層 `SomethingWouldDisappear` ID：`19-_XhXqxJtBpb7CaT92l0118bKfKkmm6`
- [2026-11-18 備份 ZIP](https://drive.google.com/file/d/1i6T5eJCEH1Pj_wljvNv_u6OwRhPZtaAE/view) 與 [README 遊戲清單](https://drive.google.com/file/d/1xxt2xTBduBSmPbxrHY27stkPrHB2-Nxf/view) 仍在原資料夾。

ZIP `Game-Patches-Backup-2026-11-18.zip`，86,087,243 bytes，SHA-256 `d59daada3a165c809177ee3471af2d251631da2f703b33556021a0aa56e2e08d`。Drive 顯示 `shared=false`。

這是私人保存快照，未公開發布。公開搜尋網站或 GitHub 發行版屬另一項工作，不是這種保存方式。

## 備份範圍與查回

- 本機原始來源可從 ZIP 內 `sources-and-sha256.json` 查回，不依賴 Codex 工作目錄仍存在。
- Connector 沒回傳雜湊，未做雲端下載驗證。不要把這次核對說成全部遊戲補丁已重新實測。
- 範圍：Minutescape、Idle Spiral、Kin and Quarry、Sixty Four、Particul、Max Manos、Unfair Flips。包含可安裝版本、原始修改工具、實驗 diff 與必要的私人還原素材，不能整包當作公開發行版本。

各遊戲的查回區別：

- **Max Manos 有補丁產物**：本機工作區相對路徑 `work/draw-test/data.win`，並有 `patch_draw.csx`、`draw_end_step.gml`，依賴的是 `work/draw-audit/gml_Object_objCTRLgame_Draw_75.gml`。補丁產物與原版還原檔都已備份。這是跳幀實驗，測完已還原原版，不要只描述成設定指南。
- **Unfair Flips**：目前找到的證據是 Steam `-screen-quality Low` 與 NVIDIA 個別設定，未找到獨立遊戲補丁包；已查主、子聊天，都是設定調整。不能因此斷言從未做過其他補丁。條件與還原方式見 `unfair-flips-unity-vsync.md`。
- **Minutescape**：三版 ZIP 可用原版 build 25433331 在獨立目錄重建。
- **Kin and Quarry**：11 個安裝中的 GDScript 與留存副本一致；備份另收載入設定和未提交的 Godot 引擎實驗 diff。引擎實驗未驗證為穩定版。
- **Sixty Four**：分別保留輸出 source 與 installed 模組。其中三個模組不同，尚未合成單一已驗證安裝包。
- **Idle Spiral**：已有公開歸檔 Release；備份另收早期版本與舊工作樹暫存 diff。
- **Particul**：收錄歷史修改腳本與說明，未重跑完整安裝或還原。

## 公開版本 Game Patch

- 使用者指定兩邊都要保存，GitHub 專案公開。
- 輕量公開版本名為 Game Patch，收錄 11 款遊戲的補丁原始碼、依賴版本、安裝或重建說明與驗證紀錄。GitHub 公開版本是 [swear01/game-patch](https://github.com/swear01/game-patch)；Drive 上對應位置是 `SomethingWouldDisappear/Game Patch`。原先複數的 Game Patches 及舊 ZIP 是私人歷史快照。
- 遊戲安裝檔、生成的完整遊戲容器、私人存檔與機器憑證留在私人來源。公開版本以安裝端原版檔案、輸入雜湊與可執行的組建工具重建。
- Idle Spiral 的既有歸檔 Release 由索引連結。
- 某些封裝器會將 JavaScript 片段逐位元寫進遊戲容器。發行後應從乾淨 Git 封存再核對一次輸出，特別是 Windows 存檔、ZIP 和 Git 的 CRLF/LF 轉換可能改變結果。
