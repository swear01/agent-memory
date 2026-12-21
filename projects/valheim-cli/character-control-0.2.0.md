---
title: ValheimCli 0.2.0 game-internal character controls and reliability limits
scope: projects/valheim-cli
status: implemented-runtime-unverified
updated: 2026-12-22
---

# 人物控制：改用遊戲內部方法

使用者要求 Agent 完整遊玩自己的角色，並明確要求「用遊戲內部方法，不應該用模擬鍵鼠」。0.2.0（source head `c1ebd0a8c281a40354bc4aefb583149230719c99`）已移除 WindowsInput.cs 與 SendInput。舊 head f77bf26 的按鍵／mouse 操作說明已失效，不能沿用。

原始碼 GitHub `swear01/valheim-cli`，PR https://github.com/swear01/valheim-cli/pull/2 ，branch `feat/character-control`。續作先查 PR／main／工作樹的 live state，不要假設舊的 pending 狀態仍成立。

## 官方 API 邊界（不要再找官方 SDK）

- 官方 FAQ 與 Regarding Mods 沒有官方 mod support，也沒有保證相容的 Agent／角色控制 SDK。
- 官方 SoftReference assets API 只用於資產，不是行走或戰鬥。
- BepInEx 是社群框架，console 開發指令也不是完整 Agent 控制 API。
- 來源：https://www.valheimgame.com/faq/ 、https://www.valheimgame.com/news/regarding-mods/ 、https://www.valheimgame.com/zh/support/valheim-1-0-faq/ 、https://www.valheimgame.com/support/modding-faq-for-the-asset-bundle-update-0-217-40/ 、https://www.valheimgame.com/support/how-to-enable-developer-mode/

## 遊戲內方法對照

- status / players：Player.m_localPlayer、ZNet、GetAllPlayers、位置與血量／體力。
- observe：GetInventory().GetAllItems()、Unity ScreenCapture。
- teleport：Player.TeleportTo，仍 host-only；沒有執行 goto 字串。
- input：Harmony prefix 修改每次 Player.SetControls 的參數，原版方法照常執行。
- look：Player.SetMouseLook，角度增量。
- action：Player.Interact（private）、UseHotbarItem、InventoryGui.Show/Hide、Hud.TogglePieceSelection、HideHandItems、StartGuardianPower、UpdatePlacement（private）、m_placeRotation（private）。
- ui：Unity EventSystem.RaycastAll／ExecuteEvents，遊戲 Canvas click/scroll。
- stop：取消 managed lease／epoch，下一 game tick 中性控制。

沒有 Windows SendInput、Terminal.ConsoleCommand 註冊、TryRunCommand 或任意 console execution。F5 不會新增 valheim/input/observe 指令，它們是外部 Node CLI 操作。

## 控制架構與指令

- 必須用 Harmony prefix 修改原版每次 `Player.SetControls` 的參數，不能在 Plugin.Update 單次送控制值。原因：1.0.17 的 PlayerController.FixedUpdate 每次都會呼叫 SetControls，TakeInput=false 也送零控制，單次呼叫會被覆蓋。
- 要核對的參數名稱：movedir、attack/attackHold、secondaryAttack/secondaryAttackHold、block/blockHold、jump、crouch、run、autoRun、dodge。
- ToggleBlock 會切換 m_blocking，不能只在結束時送 block=false。prefix 依目標 hold 狀態調整 toggle，並取消原有 autorun。
- `input --move-x -1..1 --move-z -1..1 --actions attack,secondary,block,jump,crouch,run,dodge --ms 200 --confirm`：方向相對視線，斜向正規化；50–5000 ms；attack/block 有 press/hold，jump/crouch/dodge 一次觸發。蹲下是切換狀態，停止不會撤銷已發生的動作。
- `look --yaw 30 --pitch -10 --confirm`：直接呼叫 SetMouseLook，角度增量。正 yaw 向右，正 pitch 向下。可在 lease 中轉視角，不延長 lease。
- `action --action interact|slot|inventory|build-menu|hide|guardian|place|rotate` 走原版方法。slot 需 1..8，rotate 需非零 scroll ±10。
- place 設 m_placePressedTime 並進入原版 UpdatePlacement，保留材料、體力、技能與 cooldown 檢查。不要用 raw TryPlacePiece／PlacePiece，它們本身不完成扣材料與體力流程。
- `ui --ui-action click|scroll --pointer-x 0..1 --pointer-y 0..1`：只派給遊戲 Canvas，沒有 OS 游標或鍵鼠注入。電腦背包搬物品用「點物品，再點目的地」，沒有拖曳協定。原版 InventoryGrid.OnLeftDown 已支援這個操作。
- 舊的 --keys／--buttons／--mouse-x／--mouse-y／mouse 已從 0.2.0 移除。CLI 與 DLL 必須一起更新。

## 權限與停止

- AllowControl 預設 false。要求自己擁有的本機角色、活著、在前景、沒有聊天／文字／主選單等。
- 移動、戰鬥與 look 會被 inventory／map／store／build selector 等 UI 阻擋；UI 動作需要相應 UI 開啟。
- 普通控制可加入者使用，不需 OP。teleport 仍 host-only，且有獨立的 AllowTeleport。
- F12 撤權。stop 由網路執行緒只取消 managed lease；20 ms watchdog 不碰 Unity。
- 下一個遊戲控制 tick 送 neutral frame，再恢復人工輸入。切換人物、失焦、撤權、stop 都會讓排隊中的控制失效。
- 卡住的 Unity thread 恢復前，不能更新人物狀態。

## 寫入 ID 與錯誤回覆

- 固定最多 65,536 個 started／uncertain 寫入 ID，達限要求重啟（每秒一筆約 18 小時）。此限制未改。
- 不能自動重送結果未知的寫入。
- 預期的執行前拒絕（空快捷列、沒有準星目標、UI 無命中）使用 ActionRefusedException。Dispatcher 回覆具體原因與 cancelled，Server 不保留寫入 ID。
- 遊戲 callback 執行後的例外仍回覆 uncertain 並保留 ID。不能廣泛 catch InvalidOperationException 當成 cancelled。

## 尚未驗證的範圍（不要當作已完成）

- 目前只證明：實際 1.0.17 assembly_valheim.dll 可獨立編譯；metadata 核對到私有欄位、Harmony 參數名稱，產物無 P/Invoke／WindowsInput。UI reference（Unity3D.UnityEngine.UI 2018.3.5.1）只供編譯，不隨包發佈，遊戲提供 runtime。
- 尚未證明：遊戲實際載入、Harmony 與其他 mod 並存、真實 UI、GPU 截圖、多人、耐久、自主通關。
- 使用者選擇先保留目前遊戲，只完成程式與自動測試。未重開 SWOP 正式遊戲、未把 DLL 安裝到正式 profile、未操作人物。
- 內部私有方法與欄位可能因更新改變。必須在獨立測試 profile、角色、世界下，依 docs/agent-play.md 實測。
- 0.1.0 的短程實測不能替代新功能的驗證。
- 本機實際 DLL 與反編譯只能在本機研究，不能提交或公開。
- 中文操作方式與驗證結果位於 `<project-root>/outputs/ValheimCli-0.2.0-操作方式.md`、`<project-root>/outputs/ValheimCli-0.2.0-驗證結果.json`；zip 為 `<project-root>/outputs/ValheimCli-0.2.0-experimental.zip`，包為 `<project-root>/outputs/valheim-agent-cli-0.2.0.tgz`。
