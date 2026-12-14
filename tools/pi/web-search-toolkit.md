---
title: Pi web-search credential 空值、shell 展開與設定回讀
scope: tools/pi
status: active
confidence: high
created: 2026-08-26
updated: 2026-12-14
tags: [pi, pi-web-access, web-search, fleet]
---

以 `playground/docs/web-search-toolkit-plan.md` 及現行安裝的 extension 核對版本與能力。2026-08-26 的實測為 `pi-web-access` 0.25.0，8/30 已有 0.27.0 部署紀錄。不要從這些歷史 rollout 推定目前安裝、可用 provider 或帳戶額度；[Pi 安裝核對](../hapi/fleet-codex-pi-install.md) 說明如何讀回實際本機入口。

## 可重現的設定坑

- `~/.local/bin/pi-websearch-apply` 從 `~/.pi/web-search.json.template` render `~/.pi/web-search.json`。只為已設定且非空的憑證寫入引用，用時才讀取憑證。共享 home 只 render 一次，各 runner 使用的設定與實際搜尋要各自讀回。
- credential command 的內層 shell 必須收到原樣的變數引用。用雙引號包 `sh -c` 的命令可能使外層 shell 先展開 `${X:-}` 成空；內層引用要用單引號。若 helper 使用 `${!k}`，它需要 Bash，`dash` 不支援。
- `command-empty`／`environment-empty`：0.25.0 的空 credential 會直接失敗，不會回退 keyless Exa MCP。刪掉無值引用，別以空佔位值保留 provider；驗證只記解析狀態，不顯示值。
- Firecrawl 在 0.25.0 沒有預設 base URL，template 當時需明確設定 `firecrawlBaseUrl`。專用 provider 是否參與 auto/all 順序和收費，重試前看當前設定與指標。402 不能只憑歷史費額判定。
- 若原設定已有空的 placeholder 行，append-only 合併可能跳過真正應填的項目；應由目前的憑證來源安全更新後重新產生設定，避免印出完整設定或憑證。

## `command-failed`：`~/.secrets` 必須連 `dash` 都能 parse

症狀：工具回 `Error: Exa credential resolution failed: command-failed`，`Provider: unknown`。

- 0.48.0 用 node `exec` 跑 credential command，Linux 上就是 `/bin/sh -c`，而 Ubuntu 的 `/bin/sh` 是 `dash`。`!sh -c '. "$HOME/.secrets" …'` 其實是第二層 `dash`。
- `~/.secrets` 用了 bash 才合法的 `anthropic-use-lab() { … }`（函式名帶 hyphen）時，dash 對整份 `-c` 字串 parse 失敗（exit 2）就中止，連前面的 `export EXA_API_KEY` 與後面的 `printf` 都不執行，輸出空 → 非零結束 → `command-failed`。`sh -n ~/.secrets` 可重現。
- 修法（2026-12-14 使用者決定）：`~/.secrets` 只放憑證，一行一個 `NAME=value`，分組加短註解。函式、alias 放 `.bashrc`/`.zshrc`；非 secret 設定也不放這裡：gateway 的 `DEEPSEEK_GATEWAY_PORT/NVIDIA/OPENROUTER` 放 `~/.config/deepseek-gateway/settings.env`（renderer 會讀，transfer_MAC PR #128），`DEEPSEEK_API_KEY/GATEWAY_API_KEY/BASE_URL=local-gateway…` 放 rc 檔。使用者不要保留任何含 key 的備份：`.secrets.bak*`、`cliproxy.yaml.bak-*`、`~/.config/deepseek-gateway/archive/` 都已在 2026-12-14 全部刪除。改完並驗證後，當場把備份刪掉。那兩個切換函式已從三份 `.secrets` 搬到 `.bashrc`/`.zshrc`。開頭與結尾的 `case $-`／`unset` keybag 區塊是刻意保留的（防止沒 export 的變數外流），也是 POSIX 合法語法。所有 provider 都用同一條 `!sh` 指令，所以一個語法錯誤會同時廢掉 exa/brave/tavily/serper 全部。
- 實驗室機器（zeus/valkyrie/athena/cthulhu/mazu，共用 NFS home）的 `/bin/sh` 是 bash，不會出現這個錯誤，`sh -n` 也會過；Mac 的 `/bin/sh` 同樣是 bash。只有 oracle 會發作。所以檢查一律用 `dash -n ~/.secrets`。`.secrets` 共三份：Linux 共用 home、oracle、Mac。
- 驗證：`dash -n ~/.secrets`、`bash -n ~/.secrets`，逐條跑 `~/.pi/web-search.json` 內每個 `!` 指令看 rc 與長度，最後實際呼叫一次 web_search 看回 `Provider: exa`。
- 為什麼沒 fallback：auto 鏈只有一般錯誤會 `fallbackErrors.push` 到下一個 provider；`catch` 明確 `if (err instanceof CredentialResolutionError) throw err`，憑證類錯誤是設計成直接爆掉（0.48.0 `gemini-search.ts`）。`isExaAvailable()` 又固定回 true，所以 exa 一定被選中。要回退只能修憑證來源或改設定，不要等自動跳。


[原始設定、提供商快照及驗證](https://github.com/swear01/agent-memory/blob/f4e2dfbea776667f5b468d76c07353fb4e0977a4/tools/pi/web-search-toolkit.md)
