---
title: HAPI 的 Codex 模型清單：限制可選模型、缺新世代模型、initialize timed out after 30000ms
scope: tools/hapi
status: active
updated: 2026-12-28
tags: [hapi, codex, model-catalog, allowlist, model/list, cache, startup]
---

# HAPI 的 Codex 模型清單

清單來自 Codex app-server 的 `model/list`，中間有兩層快取：runner 的結果快取，和 app-server 啟動時的 catalog 快照（0.157.1 實測：改了 `model_catalog_json` 沒效果時，要重開 app-server，等 runner 快取到期沒用）。

## 限制可選的模型

- 用絕對路徑的 `model_catalog_json` 限制清單。路徑或檔案缺失時 client 曾 fail open 到內建 catalog。每個獨立 home 各要一份，共用 home 只寫一次。
- hidden 的 `codex-auto-review` 不會出現在 picker，篩選 catalog 時要另外保留。

## 缺新世代模型

- 查同帳號、同 client 的 live catalog 和 `minimal_client_version`。例如 2026-11-19 時 0.165.0 看不到 6.2，0.170.0 可以。桌面 app 自帶另一版 app-server。
- 不要拿 `models_cache.json` 代替實際 catalog。

## 開選單很慢，或 `Codex app-server request 'initialize' timed out after 30000ms`

- 儲存慢見 [NFS 冷啟動](codex-nfs-cold-start.md)。
- [#1938](https://github.com/tiann/hapi/pull/1938)（已合併）：按需求啟動，只快取成功的非空結果，以 `config.toml`、`auth.json` 和 catalog 的指紋失效。沒有本機檔變更的 provider 變動要等 TTL。
- Session RPC 缺失時，用 `503 rpc_target_missing` 讓 web 退回 machine 清單；通用的 500 不可一律退回。建立頁的 Default 不能等清單。

私人細節：用 `qmd.sh --private` 搜尋「預設 model Codex 模型清單」。
