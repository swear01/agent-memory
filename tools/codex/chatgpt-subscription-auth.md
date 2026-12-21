---
title: Codex fleet 固定使用 ChatGPT 訂閱登入
scope: tools/codex
status: active
updated: 2026-12-22
---

# Canonical 設定

`~/.codex/config.toml` 頂層設定：

```toml
forced_login_method = "chatgpt"
```

使用已存在的 transfer_MAC renderer 管理；先發現實際 checkout，再從其根目錄執行：

```sh
python3 scripts/sync-ai-agent-configs.py render-codex-auth --dry-run
python3 scripts/sync-ai-agent-configs.py render-codex-auth
codex login status
```

完整 `render` 同樣會套用。獨立 `render-codex-auth` 只改登入欄位，保留模型、MCP、profiles 與專案設定；不另建 Codex wrapper。部署前須已有 ChatGPT 登入，這個欄位不會代替使用者登入。

# 注意

- Mazu 共用 home 只寫一次，再逐台讀回。
- 新啟動的程序才載入設定；既有 Codex／App 需重開。
- 驗證拒絕 API key 登入：用臨時 `CODEX_HOME`、假金鑰與 file credential store 隔離測試，`codex login --with-api-key` 與以 `CODEX_API_KEY` 執行的 `codex exec` 都應 exit 1 拒絕啟動，且不建立 auth.json。
- Windows swop 的做法：把 renderer 腳本 scp 過去，執行 `python <script> render-codex-auth`；備份在 `~/.codex/backups/config.toml.before-chatgpt-auth-20261209`，`codex login status` 仍應為 ChatGPT。swop 沒做假金鑰拒絕測試。
- 送修中的 Athena 未驗證。重做時核對 HAPI 現行 handover 和各主機有效設定。
- 這是使用者預設設定，CLI `-c`、profiles、不同 `CODEX_HOME` 可覆寫。需要管理員限制時另用 system requirements 的 `allowed_login_methods = ["chatgpt"]`，目前未部署管理員政策。
- 官方依據：<https://developers.openai.com/codex/auth/#enforce-a-login-method-or-workspace>。repo `docs/mac/40_AI_Agent_MCP_and_Skills.md` 記錄此政策。
