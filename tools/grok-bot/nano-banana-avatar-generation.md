---
title: Grok Bot 頭像用 Nano Banana 生成與無閃爍 GIF 管線
scope: tools/grok-bot
status: verified
created: 2026-10-09
updated: 2026-12-22
tags: [grok-bot, nano-banana, vertex-ai, gif, ffmpeg]
---

# Grok Bot 頭像用 Nano Banana 生成與無閃爍 GIF 管線

## Style 與生成 prompt

- 症狀：頭髮的軟漸層在 16 格間漂移，GIF 會閃爍。
- 做法：用 `gemini-nano-banana-3` 生成 4×4 序列圖時，將 `2D flat-color anime cel-shaded, strictly flat fill colors, hard-edged 2-tone toon shadows, NO soft gradients, NO airbrushing` 放在 prompt 最前面。

## 頭圍比例、帽子與耳羽

- 統一多隻角色的頭圍比例（如 `01-grok-bot` 的大頭＋極小身體）時，只傳入基準輪廓 sheet 當參考圖，並以文字描述新角色細節。
- 若同時傳入舊版柔和厚塗或高帽子原圖，比例會被拉回約 1.8 頭身。
- 鎖定的比例：臉頰＋髮寬佔格寬 `~70–75%`、下巴落在格高 `~72%`、極小身體縮在下巴正下方。
- 戴帽角色（學士帽、水手帽、貝雷帽、軍帽）要明確要求將帽子壓扁戴低，微遮額頭／瀏海上緣。
- 獸耳與耳羽角色（如 `04-hapi-owl`）要求耳羽壓低貼齊頭頂兩側。不可保留高聳垂直耳羽或額外 `10–12%` 頂部留白，否則臉部會被等比縮小。
- 生成後逐格從 `2048×2048` 原圖偵測前景包圍盒，依 `clamp(max_h + 0.02*cw, 0.85*cw, 0.94*cw)` 置中緊貼裁切為 `256×256`，再與 `01-grok-bot` 並排目視比對頭圍後匯出。

## Vertex AI Express Mode 區域路由

- 症狀：`VERTEX_API_KEY`（Express Mode）若未指定 `location`，邊緣閘道會依出口 IP 導向 `asia-southeast1`。`global`-only 模型（如 `gemini-nano-banana-3`）因此回 `404 NOT_FOUND`。
- 若只傳 `location="global"` 不傳 `project`，會回 `403 project None`。
- 解法：從錯誤訊息取出綁定的 Project Number，同時傳入 `project` 與 `location="global"`：

```python
genai.Client(vertexai=True, api_key=<VERTEX_API_KEY>, project=<project_number>, location="global")
```

- 這樣可穩定產出 `2K`（`2048×2048`）原圖。多隻生成時採逐隻序列呼叫（間隔約 4 秒），避開 RPM `429`。

## 無閃爍與可讀節奏的 GIF 編碼

- `ffmpeg` 兩階段使用 `palettegen=max_colors=256:stats_mode=full` 搭配 `paletteuse=dither=none`。不要用 `sierra2_4a` 誤差擴散，否則平塗色塊會產生噪點爬動。
- 每格時長對齊 `10ms` 倍數。16 個關鍵姿勢的總循環約 `3.2–3.8s`：快速過渡 `80–110ms`、一般律動 `140–160ms`、笑點定格 `300–420ms`、待機呼吸合計 `~600ms`。
