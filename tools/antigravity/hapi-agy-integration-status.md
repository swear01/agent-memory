---
title: HAPI × Antigravity (agy)：登入、模型 effort、用量頁與 transport 排查
scope: tools/antigravity
status: active
updated: 2026-12-28
tags: [antigravity, agy, hapi, login, effort, transport]
---

權限模式、MCP 工具與工具卡片見 [agy 的 ACP 權限與 HAPI 工具](hapi-agy-acp-permissions-and-tools.md)；答完仍顯示思考中見 [ACP 回合不結束](acp-turn-never-ends.md)。HAPI 的 agy 只有 remote mode，沒有本機 PTY 介面。

## 登入

先在該 runner 所用的同一個 home 跑 `agy -p "reply only with OK"`。以推論結果為準，不要讀出憑證內容。OAuth 步驟見 [agy 登入排查](agy-consumer-oauth-login.md)。

- **session 只有 user 訊息（stopped without replying）**，或 runner 只印 `[agy-headless] Starting headless driver` 就 cleanup：上面的探測若回 `Authentication required`，就是 token 失效，要人工做瀏覽器 OAuth。HAPI 不會把這個錯誤顯示到 session。
- **瀏覽器登入已完成，仍顯示 `Antigravity is not signed in. Sign in with the agy CLI`**（agy 1.6.1）：
  - 新版把登入寫進 `antigravity-oauth-token-unified`。無 keyring 的機器在 HAPI 清掉 `SSH_*` 後，會改讀舊的 `antigravity-oauth-token`；舊檔壞掉就出現 `failed to unmarshal token`、`Silent sign-in failed`。
  - `GEMINI_FORCE_FILE_STORAGE=true` 不夠，要 `AGY_CLI_FORCE_FILE_TOKEN_STORAGE=1`。驗證：`env -u SSH_CLIENT -u SSH_CONNECTION -u SSH_TTY AGY_CLI_FORCE_FILE_TOKEN_STORAGE=1 agy -p "reply only with OK"`。
  - 不要在通用程式裡一律設這個變數：agy 會完全不讀系統 keyring，只登入在 keyring 的人變成未登入，或默默用到檔案裡的舊帳號。[#3031](https://github.com/tiann/hapi/pull/3031) 先查預設位置，未登入且 token 檔存在時才改用檔案。
  - token 被拒後 agy 不會刪檔，檔案存在不代表有效。日誌在 `~/.gemini/antigravity-cli/log/acp-server-*.log`。
- 修好登入後，先前失敗的 session 要再送一則新訊息才會啟動 agy。

## 用量頁顯示 `Antigravity auth check timed out`

這不等於沒登入；真的沒登入是 `Not signed in to Antigravity`。HAPI 先跑 `agy models` 確認登入，上限 10 秒，而 agy 放在慢的 NFS home 時單這步就可能要 8–19 秒。改用 `agy usage --json`（1.5.22 起）可一次拿到登入狀態與用量，未登入時很快報錯，也不會跳出登入流程。修正見 [#3119](https://github.com/tiann/hapi/pull/3119)，慢的 NFS 主機上未實測。

## 模型與 effort

- 模型清單用 `agy --output-format=json models`；該模型支援的 effort 用 `agy -p /effort --output-format json` 讀 `command.data.available`，不要照通用 help 猜。
- 帶 effort 後綴的 model id 與 `--effort` 同用會報 `--model <id> conflicts with --effort=<level>`。用 base model 加 `--effort`。失敗時 `response` 可能為空，要讀 `error`。
- 啟動時先回報 bootstrap 與 lifecycle/kill，再等 catalog。冷 cache 探測與 startup deadline 同為 15 秒，順序顛倒會先殺 wrapper。

## 舊的 stream-json transport

[#2870](https://github.com/tiann/hapi/pull/2870) 移除它，之後 `agy acp` 起不來會直接報錯，不再退回舊模式。自己直接用 `agy --input-format stream-json --output-format stream-json` 時：

- 逐行送 `{event:"user",message:{content:prompt}}`。`result` 結束該輪，process close 才結束 transport。
- 換設定要關 stdin 重啟，再用 `--conversation` 恢復。
- 空白輸入 exit 1，`/model` 等原生命令 exit 2，寫入前先攔截。
- `result` 的 `num_turns`、usage、duration 是 session 累計值。

私人細節：私人庫 `tools/antigravity/fleet-and-preferences.md`
