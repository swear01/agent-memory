---
title: Claude Desktop Remote Control 手機 Offline：重新登入並接回原對話
scope: tools/anthropic
status: active
updated: 2026-12-28
---

手機 Claude Code 的本機對話顯示 Offline 或要求電腦重新登入時，先查 Mac 的 `~/Library/Logs/Claude/remote-control.log` 與 `main.log`。若有 `auth_stale (no_auth)` 或 `session_stale_relogin`，即使 App 有開、Remote Control 開關還亮著，桌面登入仍須更新。CLI 的 `claude auth status` 正常不能證明 Desktop 已登入。

1. 在 **Claude Desktop** 點 **Sign in again**，用同一帳號登入。瀏覽器會顯示 **Finish sign-in in the Claude app**，再點 **Open Claude** 返回 App。如果舊 OAuth 分頁最後卡在 `localhost` 的 `ERR_CONNECTION_REFUSED`，先確認本機回呼是否仍有程序接收；沒有就回 Desktop 發起新流程，不用舊分頁。
2. 等日誌出現 `auth stale ended`、`watch: connecting → connected` 和工作資料夾重新註冊。**逐一檢查原本需要手機連線的對話**：一個對話顯示 Connected，其他對話仍可能 Offline。打開原對話；若右側找不到 Remote Control，開啟 **Session rail**，必要時先收起內建 **Browser** 面板。若 Remote Control 關閉就重新開啟，再用 **Open in Browser** 或 Claude Code 網頁清單逐筆確認 **Connected**；歷史訊息裡的舊登入錯誤不會消失，不用理會。若網頁另外要求裝置驗證，用同一帳號重新登入網頁後再查。

## 不是登入問題：那台電腦的 Remote Control 沒開

症狀：另一台電腦的 Desktop 有開、也已登入，手機或 claude.ai/code 卻完全看不到它的 session。`remote-control.log` 狀態停在 `off`（`pending → off`，`trigger=gate`），而且 `register_ok=0`、`sessions=0`。

- 這個設定每台電腦各自獨立。在那台的 Settings → Claude Code 打開「Connect new sessions to Remote Control」；成功時 log 出現 `intent default → on (switch)`、`watch: connected`、`serving`。
- 它只管新 session。資料夾已註冊但 `sessions=0` 時，原本就開著的 session 要在自己的工具列另外打開（未驗證）。

## 重開後畫面空白

不要先重置 App 資料：登入按鈕曾在稍後操作 Help → Troubleshooting 時才出現。沒有證據顯示停用 GPU 或清快取是必要條件。

來源：[Anthropic Desktop 認證排解](https://code.claude.com/docs/en/desktop#403-or-authentication-errors-in-the-code-tab)、[Remote Control 文件](https://code.claude.com/docs/en/remote-control)。
