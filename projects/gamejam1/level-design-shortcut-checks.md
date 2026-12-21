---
title: PHASE 關卡設計、捷徑檢查與 Verto 輸入容錯評分
scope: projects/gamejam1
status: active
updated: 2026-12-22
tags: [PHASE, Gamejam1, level-design, shortcut, spike, dash, route, simulator, tolerance, solver, dotnet]
---

下列是 PHASE 第 1 章草稿（`Assets/Scenes/Drafts/Color*.unity`）關卡設計時檢查捷徑與路線的做法，以及 Verto 的輸入容錯評分工具。

## 彩色尖刺的起跳規則

- `Jump()` 先 `Shift()` 換色再立刻 `CheckInteractions()`，站在尖刺根部時用「跳完的新顏色」判定。
- 紅刺（mask 1）只能在藍色時起跳（跳完變綠仍安全），在綠色時起跳會變紅當場死亡。
- 雙色尖刺（mask 3/5/6）只有一種安全色而且下一色必定致命，只能走下去，不能從上面起跳。
- 這條規則可以讓地板謎題每一步只剩一種顏色可行，也是衝刺打不穿 1-4 的原因。

## 移動可達範圍（設計捷徑封鎖時用）

- 一般跳：上升 27 px，同高水平 62 px；跳＋水平衝刺約 104 px；跳＋上衝刺 73 px。
- 地面衝刺接跳（hyper）水平 325 px/s。
- 蹬牆跳只要離牆 3 px 內就會觸發，不必貼牆。禁止區域測試要把牆旁那一欄一起禁掉，不然會誤判「這段牆不需要」。
- 上方 5 列內的彩色地板接縫、白色平台邊緣，都能從下面抓住爬上去（顏色對的時候）。
- 層距 7 格（56 px）的三層房間擋不住上衝刺；教學房要防衝刺得用更高的層距（捲動房間）。
- 白色平台是任意換色的「跳點」，放在後段平台的衝刺範圍內會讓顏色限制失效。

## 驗證工具與坑

- 用 dotnet 主控台把正式 `PhaseController.cs`、`Laser.cs`、`Crystal.cs` 編進來做分段最佳優先搜尋（server GC＋平行展開），比 Editor 內搜尋快約 10 倍。
- 整房 BFS 會爆，要用分段目標和禁止區域。
- 地圖一定要從 scene 匯出，不要手抄。手抄 `PhaseDemo1.1` 時右牆錯一欄，搜出一條實際不存在的捷徑。從 scene 重新匯出後找到真的捷徑（沿底部衝刺從右牆下方出去，135 格），並用路線工具與實機鍵盤重播確認。
- 掛在 `PhaseSandbox` 上的重播協程，在出口載入 Build Settings 裡的下一個 scene 時會被銷毀，`finally` 不會執行。要在 `SceneManager.activeSceneChanged` 裡還原 `InputSystem.settings`、移除虛擬鍵盤並回報結果。
- 正向進房（`checkpointOnEntry`）會把玩家放到出生點並重設為紅色。房間出入口高度只影響切換畫面是否連貫。

## 輸入容錯評分工具（Verto）

- 工具：`Assets/Phase/Tests/Editor/PhaseTolerance.cs`，用 `dotnet run -c Release --project Verification/Tolerance` 產生 `Verification/ToleranceReport.md`。文件 `Documentation/Tolerance.md`。
- 分級（60 Hz 幀數視窗）：tight ≤ 3、moderate 4–12（目標帶）、free ≥ 13。關卡判定 in band / too tight / too loose。
- Umbrella（924 塊、160 雷射）全報告約 8 分鐘。
- 控制器的危險只隨跳躍改變（無時間驅動），所以 A* 合併狀態只需位置、速度、顏色、平台位置等。
- Gear 的 Z 字形要把右緣落腳點高度放進啟發函數才找得到路。
- **搜尋路線的視窗被誤判成 1 幀**，常見於空中急停、牆跳等「技巧」。對策：
  - 方向變換加上成本。
  - 刪除多餘繞路，後續輸入以位置錨定重放。
  - 多組搜尋設定取最寬鬆路線，再加上錄製路線。
- **單一的「位置錨定」後續輸入模型會誤判緩衝跳**（例：level-a 某跳實際 ±3 幀可過卻判 1 幀）。改為「位置錨定或保持節奏」任一能恢復即算成功。

## Verto 只剩跑跳＋蹬牆後的重做（level-b）

- 一般跳最高約 28 px；每步上升 2 格、水平間距約 6 格、3 格寬的落腳點，用 4–6 幀的輸入視窗就能過，節奏感也自然。
- 單色柱子只在自己的顏色可蹬。用「跳上前一色平台 → 撞柱時剛好是柱色 → 蹬牆跳多換一色」強制蹬牆，下一個落腳點放「兩色之後」的顏色。直接跳過去會落在暗掉的平台上穿過去。
- 單色柱子會擋同色雷射：全高紅柱在左時，左邊射來的紅雷射無效，只剩右邊有用；綠柱在右同理。雷射配色要先排除這種被擋死的組合。
- 右緣出口在房間底下也算：玩家掉到 `y > Height + 14` 之前，只要 `x + w > Width` 就換關。只有 1 格厚的右牆，底下的縫可以從下面鑽出去，要用 2 格厚。
- 選雷射帶的做法：先錄好路線，再對每個（列、左右、顏色）各加一條雷射重播路線。能過的顏色就是「路線經過時是安全色」的候選。三色都能過的代表路線根本沒經過那一列。
- dotnet 搜尋用 6 幀為一步的巨集動作（左右/不動 × 跳/不跳）。狀態鍵在地面用整數位置，空中用 2 px、速度/15 粗格，單房 BFS 約 25–50 秒。
- 跨關的實機鍵盤重播：由靜態腳本在 `InputSystem.onBeforeUpdate` 裡（只處理 Dynamic update）用 `(Controller.time - 進房時間) / Dt` 當路線索引排入鍵盤狀態，再設定 `Time.captureDeltaTime = Dt`。換 scene 時腳本不會被銷毀，每幀都對得上，level 3→4→5 零死亡。
