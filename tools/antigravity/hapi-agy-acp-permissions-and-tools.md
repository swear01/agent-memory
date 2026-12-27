---
title: agy 的 ACP 權限模式、HAPI peer 工具與工具卡片
scope: tools/antigravity
status: active
updated: 2026-12-28
tags: [antigravity, agy, acp, hapi, permissions, mcp]
---

## 權限模式（agy 1.5.21 以原始 ACP 協定實測）

- mode 有 `default`、`accept-edits`、`auto`、`plan`。`default` 連 `date` 都問；`auto` 放行 `date` 這類安全指令，**寫檔仍送 `session/request_permission`**，無人看管的工作不能靠它寫檔。
- 全部放行只有啟動旗標 `--dangerously-skip-permissions`。它不是 mode，切換要重啟；加了之後 `availableModes`、`currentModeId` 與沒加時相同，不能靠它們判斷。
- `agy -p --mode auto` 曾警告「not available for this account」後改用預設模式，exit code 仍是 0。要看警告。
- HAPI 的 `always-proceed` 原本讓 agy 停在 `default`，由 HAPI 逐次代按同意，所以 agy 端顯示 `default` 不代表設定沒生效。[#2721](https://github.com/tiann/hapi/pull/2721) 改成只在該訊息執行期間用 `auto`，結束切回；閒置時也留在 `auto`，會讓 agy 自己醒來時用到已取消的權限。
- 原生權限由 `settings.json` 的 allow/deny 與 CLI mode 控制，不能從其他 HAPI flavor 的 hook 行為推論。
- 測編輯權限前，先看 `agy` 是否預設啟動精簡版。曾因此誤判成「Antigravity 沒有檔案編輯工具」。

## MCP 與 peer 工具

- `agy mcp add/remove/list/enable/disable` 管理 stdio／HTTP server。CLI 讀 `~/.gemini/config/mcp_config.json` 或 workspace 的 `.agents/mcp_config.json`；IDE 讀另一份 `~/.gemini/antigravity/mcp_config.json`。看到 `No MCP servers configured` 先查 CLI 那份。遠端不能用 TUI 的 `/mcp`，要預先設定 server 與 allow rule。
- HAPI 對 agy 只開 `AGY_SAFE_HAPI_MCP_TOOLS`（`cli/src/agy/utils/systemPrompt.ts`）列出的 bridge 工具，原因是舊版 agy 會不經確認執行 ACP 提供的 MCP 工具（agy#1450，1.5.26 起已無法重現）。沒有 peer 工具時走 shell CLI，見 [HAPI 0.35 指令差異](../hapi/peer-cli-0-35-command-changes.md)。
- [#2858](https://github.com/tiann/hapi/pull/2858) 開放四個 peer 工具（2026-12-09 時未合併，先查版本），條件是 `agy acp` 回報 1.5.27 以上：
  - 比的是 ACP server 回報的版本，不是 `agy --version`。CLI 1.5.26 的 ACP server 回報 1.5.27。
  - 每次啟動 backend 都要重查，否則中途換回舊版會繞過下限。

## 工具卡片退回通用格式

`cli/src/agy/agyToolCards.ts` 把 agy 工具對到 Claude 的名稱和欄位，對不上時不報錯，只顯示通用卡片。agy 1.5.28 的真實封包：

- Edit 的內容在 `Edits: [{Target, Replacement}]` 陣列，不在最外層。
- `manage_task` 是查詢或停止背景任務。
- Read 結果帶 `Showing lines …` 表頭和行號。

三項由 [#2872](https://github.com/tiann/hapi/pull/2872) 處理。手寫的假資料抓不到這類落差，測試要用錄下的真實封包。
