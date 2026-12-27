---
title: Codex 固定使用 ChatGPT 訂閱登入，拒絕 API key
scope: tools/codex
status: active
updated: 2026-12-28
---

# Codex 固定使用 ChatGPT 訂閱登入

- 先以 ChatGPT 登入，再於 `~/.codex/config.toml` 頂層設 `forced_login_method = "chatgpt"`；它不會代替登入，已開的 Codex 或 App 要重開才生效。
- 這只是使用者預設值，CLI `-c`、profiles 或不同的 `CODEX_HOME` 都能覆寫。需要強制時，另用 system requirements 的 `allowed_login_methods = ["chatgpt"]`。
- 驗證會拒絕 API key：用臨時 `CODEX_HOME`、假金鑰與 file credential store 隔離測試。`codex login --with-api-key`，以及帶 `CODEX_API_KEY` 執行的 `codex exec`，都應 exit 1 且不建立 auth.json。

官方依據：<https://developers.openai.com/codex/auth/#enforce-a-login-method-or-workspace>

私人細節：私人庫 `tools/codex/personal-setup-and-preferences.md`
