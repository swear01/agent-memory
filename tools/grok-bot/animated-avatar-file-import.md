---
title: Grok Bot GIF 頭像的原生設定入口與 Mac 播放驗證
scope: tools/grok-bot
status: verified
created: 2026-10-09
updated: 2026-12-15
tags: [grok-bot, gif, avatar, macos, jxl, sprite-sheet]
---

## 匯入與驗證

1. 先完成循環 GIF。遇到 `The image must be non-empty and at most 5 MB.` 時，以小於 5,000,000 bytes 為保守目標，輸出後再實際解碼檢查。直接提供 Mac 檔案路徑曾回 `Could not read`。
2. 請目標 Bot 將原 GIF 原封不動複製到它的雲端 `/workspace`，再用內建的檔案路徑功能設成自己的頭像。在 0.68.1、0.78.1 Mac App 驗證播放；其他平台與工作狀態切換未驗證。
3. 核對目標的 live avatarVersion 與 Mac `roster-avatars` 快取的完整 SHA-256，解碼檢查 format、畫格、時長與循環。快取可能晚於 Bot 回覆出現。保存檔可能叫 `avatar.png`，內容仍是 `GIF89a`。
4. 用實際 App 側欄連續取樣，至少覆蓋最長循環。單張截圖、工具成功、快取一致及 headless 瀏覽器播放各有自己的證據範圍。Mail 大動作版當時只有保存與瀏覽器播放證據。

桌面裁切編輯器在 Mac 0.68.1 以 256×256 canvas 的 `toDataURL("image/png")` 經 `setAgentAvatarBytes` 保存。貼上 GIF 可顯示候選，但無法避開該裁切入口的 PNG 轉檔。

## 角色與動畫

- 使用者偏好同系列大頭、極小身體。先看 48／72 px 圓形預覽，確保臉、手或道具可辨認，動作在該尺寸有足夠幅度。頭可平順晃動。逐格重畫會使臉、手與道具的位置或比例漂移，同一原畫分層變換較容易控制。
- 使用者要求「十六張」時是 16 張循環 GIF 畫格。讀書鯨左接書、翻頁、右送出、回到空手，閉合點應放在空手姿勢，不能倒播讓書從右邊回來。檢查最後一格到第一格、時長與一般相鄰格。
- 信封要和手一起前推，維持同一隻手揮動，麥克風與握持手一起移動。多個前景遮罩先各自 source-over 形成 alpha 聯集，避免反向 compound path 在交界挖出透明洞。用最終 GIF 解碼確認顏色、遮罩、時長與圓形裁切。
- 好康 Bot 大頭版已由使用者確認。它沿用同一張頭部底圖穩定帽子與臉，真正分格開禮物盒、冒星星，再蓋回去。512×512、16 張不同畫格、2.8 秒無限循環；Mac 快取比對與實際側欄播放皆通過。

## 建立與送出

`grok-bot-cli` 0.12.4 的 `doctor` 曾找不到 `gateway-descriptor.json`。App 已登入與 CLI 已安裝不代表 gateway session 可用。原生介面可建立 Bot 並交接摘要及教材；Bot 自述雲端 hash 不能代替獨立讀回。

AXPress 或 `NSRunningApplication.activate` 回報成功後仍要讀回實際視窗。啟用後保留 run loop，確認新前景與角色名稱。在同一程序檢查前景 App、精確角色標題及空白輸入框，輸入後再查一次才送出。若 OCR 把聊天文字連到標題，縮小標題區域；避免改用任意子字串命中。更新時也可比對其他角色的 version/hash，確認操作只落在目標。

## 原圖封存

- 使用者確認 Grok Bot 頭像原圖只封存 **4×4 原始 sprite sheet**，放在 Google Drive `<GoogleDrive>/Media/My Draw/Grok Bot Icon/`（舊版 9 隻已歸檔至 `V1/`；新版 10 隻含 `10-event-bot` 放在 `V2/`，同時保留 `.gif` 與 `.jxl`）。
- 封存格式採用 **JPEG XL** 高品質視覺無損 `cjxl <src> <dst> -d 0.8 -e 8 --patches=1`（保留 24-bit 全彩與二次元細線、`--patches=1` 可對 4×4 重複區塊去重）。Google Drive 網頁端不原生預覽 `.jxl`，但 macOS Finder／QuickLook 與現代瀏覽器可看。轉檔後以 `djxl` 與 `magick identify` 確認可解碼回 `TrueColor` RGB，上傳後用 `rclone check` 驗證。
- 取原圖前先用 `magick identify` 確認為高解析 `TrueColor`，避開 `decoded/`（從 GIF 解回的 256 色 PNG）與縮小預覽（例如好康 Bot 的 `work/bighead-sheet.png` 僅 800×800，真正的 1254×1254 原圖在 `~/.codex/generated_images/`）。

## Nano Banana 3 生成與無閃爍 GIF 管線（2026-12-14 驗證）

- **Style-First 平塗賽璐璐**：使用 `gemini-nano-banana-3` 生成 4×4 序列圖時，須將 `2D flat-color anime cel-shaded, strictly flat fill colors, hard-edged 2-tone toon shadows, NO soft gradients, NO airbrushing` 放在 prompt 最前面，避免頭髮軟漸層在 16 格間漂移導致 GIF 閃爍。
- **單一超大頭輪廓鎖定與頭圍對齊**：統一多隻角色頭圍比例（如 `01-grok-bot` 的大頭＋極小身體）時，只傳入基準輪廓 sheet 當參考圖並以文字描述新角色細節；若同時傳入舊版柔和厚塗或高帽子原圖，比例會被拉回 ~1.8 頭身。鎖定「臉頰＋髮寬佔格寬 `~70–75%`、下巴落在格高 `~72%`、極小身體縮在下巴正下方」：戴帽角色（學士帽、水手帽、貝雷帽、軍帽）須明確要求將帽子**壓扁戴低、微遮額頭／瀏海上緣**；獸耳與耳羽角色（如 `04-hapi-owl`）亦須將耳羽**壓低貼齊頭頂兩側**，不可保留高聳垂直耳羽或額外 `10–12%` 頂部留白，否則臉部會被等比縮小。生成後逐格從 `2048×2048` 原圖偵測前景包圍盒，依 `clamp(max_h + 0.02*cw, 0.85*cw, 0.94*cw)` 置中緊貼裁切為 `256×256`，並與 `01-grok-bot` 並排目視比對頭圍後再匯出。
- **Vertex AI Express Mode 區域路由**：`VERTEX_API_KEY`（Express Mode）若未指定 `location`，邊緣閘道會依出口 IP 導向 `asia-southeast1`，導致 `global`-only 模型（如 `gemini-nano-banana-3`）回 `404 NOT_FOUND`；若只傳 `location="global"` 不傳 `project` 又會回 `403 project None`。解法是從錯誤訊息取出綁定的 Project Number，同時傳入 `project="<project_number>"` 與 `location="global"`（`genai.Client(vertexai=True, api_key=<VERTEX_API_KEY>, project=<project_number>, location="global")`），即可穩定產出 `2K`（`2048×2048`）原圖；多隻生成時採逐隻序列呼叫（間隔 ~4 秒）避開 RPM `429`。
- **無閃爍與可讀節奏編碼**：`ffmpeg` 兩階段 `palettegen=max_colors=256:stats_mode=full` 搭配 `paletteuse=dither=none`（避免 `sierra2_4a` 誤差擴散在平塗色塊產生噪點爬動）；每格時長對齊 `10ms` 倍數，16 個關鍵姿勢總循環約 `3.2–3.8s`（快速過渡 `80–110ms`、一般律動 `140–160ms`、笑點定格 `300–420ms`、待機呼吸合計 `~600ms`）。

## 本機連線異常排查

- `Grok Bot.app` 若出現無法連線本機電腦，可檢查 `~/.grokbot/local-exec-daemon.log` 是否出現 `ConnectError (ENOTFOUND)` 或 `watch_outage`。若公網 DNS（`1.1.1.1`）正常而本機失敗，先執行 `sudo dscacheutil -flushcache; sudo killall -HUP mDNSResponder` 清快取並檢查 Tailscale DNS（`100.100.100.100`）；若為上游 gateway 波動，daemon 會於連線恢復後自動記錄 `outcome: "reconnected"`。

歷代成品路徑、各角色規格、播放樣本與教材交接見 `git show 54da0f0adfdb3dacb3bca59a729b12975d44ec9b:tools/grok-bot/animated-avatar-file-import.md`。
