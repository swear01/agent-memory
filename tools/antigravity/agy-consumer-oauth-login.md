---
title: Antigravity CLI (agy) consumer OAuth 登入：hosted callback、等待上限與手動貼 code
scope: tools/antigravity
tool: Antigravity CLI (agy)
status: active
confidence: high
evidence: >-
  以 agy 1.2.1 在本機實測：攔截實際 authorization URL、比較無效 code 與 PKCE
  不符時的 Google 回應差異、量測 print 模式與 TUI 的等待上限、以 strace 確認
  token 落地路徑。
created: 2026-09-11
updated: 2026-12-28
tags:
  - antigravity
  - agy
  - oauth
  - pkce
  - headless
---

以下行為以 agy 1.2.1 實測。執行 `agy` 選 **Google OAuth**。該版使用 Authorization Code + PKCE S256 和 hosted callback `https://antigravity.google/oauth-callback`，要將該輪瀏覽器顯示的 code 貼回同一個 TUI。沒有本機 callback listener，也沒有 `agy auth login`。

- `invalid_grant: Invalid code verifier.`：code 與該輪 PKCE verifier 不符。關掉舊 OAuth 分頁，重開一輪，只用新的 URL 和 code。
- `invalid_grant: Bad Request`：code 無效，先查是否截斷、誤貼或過期。窄終端也可能截斷長 URL。
- `agy -p` 約 60 秒就報 `Error: authentication timed out.`；互動 TUI 實測 190 秒後仍可貼 code。
- 用 PTY 驅動時，TUI 要送 CR（`\r`）提交，print 模式則讀 LF。送錯會停在 `Signing in...`。
- 無 keyring 時當時會 fallback 到 `~/.gemini/antigravity-cli/antigravity-oauth-token`。該版未發現 `GEMINI_FORCE_FILE_STORAGE`。只用檔案 metadata 查是否新寫入，不讀出憑證。
- 啟動瞬間出現 `You are not logged into Antigravity` 可能是背景 worker 早於憑證載入。用 `agy -p "reply only with OK"` 驗同帳號的實際推論。

私人細節：私人庫 `tools/antigravity/fleet-and-preferences.md`
