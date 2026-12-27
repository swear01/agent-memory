---
title: Pi 的 OpenAI Codex 登入：pi auth status 失敗、檢查 readiness、遠端代跑
scope: tools/pi
tool: Pi coding agent
tags: [pi, openai-codex, oauth, login]
status: active
created: 2026-08-30
updated: 2026-12-28
---

# Pi 的 OpenAI Codex 登入

`pi auth status` 和 `pi auth list` 會直接失敗，因為沒有不帶 provider 的通用狀態查詢；這不代表登入壞了。要指定 provider：

```bash
pi auth check --provider openai-codex --json
```

正常時包含 `"status":"ready"` 與 `"authType":"oauth"`；登入失效時曾回報 `invalid_state`，重新登入（`/login openai-codex`，無瀏覽器的主機選 `Device code login (headless)`）後恢復。登入完成訊息不足以證明模型可用，再做一次最小模型呼叫。

## 由 agent 遠端代跑（使用者只在瀏覽器輸入代碼）

`pi auth login openai-codex --no-browser` 需要 TTY；在背景跑 `ssh -tt host 'pi auth login openai-codex --no-browser'`，從輸出抓 `https://auth.openai.com/codex/device` 與代碼給使用者，完成後程式自動寫入 `auth.json`。Windows 的 stdin 不能是 `/dev/null`（會立刻結束），改用 `(sleep 1200) | ssh -tt ...`。

私人細節：用 qmd.sh --private 搜尋「Pi 擴充部署 bash timeout」
