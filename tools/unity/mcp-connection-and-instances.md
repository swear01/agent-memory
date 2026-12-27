---
title: "Unity MCP 連不上：No Unity Editor instances found、沒有任何 Unity 工具、測試卡在舊 job"
scope: tools/unity
status: active
updated: 2026-12-28
tags: [unity, unity-mcp, uvx, roslyn, domain-reload]
---

以 `com.coplaydev.unity-mcp` v9.7.1 為準。

- **`No Unity Editor instances found`，HTTP server `/health` 卻正常。** Editor 可能用 stdio 模式在本機 TCP 埠（6400、6401…）監聽，沒有向 HTTP server 註冊。可以直接連那個埠：每則訊息是 8 byte big-endian 長度加 UTF-8 JSON，回應格式相同。
- **refresh 後 `Connection refused`。** domain reload 會暫時斷線，埠號也可能換。讀 Unity MCP 的狀態檔或列出 Unity 程序的監聽埠再重連，不要寫死埠號。
- **client 設定裡有 server，session 卻完全沒有 Unity 工具。** 可能是 `uvx` 參數帶 `--no-cache --refresh`，每次啟動都下載約 73 個 Python 套件，initialize 逾時。先手動跑一次 server 的 `--help` 填滿快取，再開新 session。拿掉那兩個參數是建議做法，未測。
- **測試不肯開始，因為舊 job 還是「running」。** Editor 回報 `tests.is_running=false`，MCP 卻留著舊的 Play Mode job。停止 Play Mode、觸發一次 refresh／compile，再開始測試。砍掉 MCP server 程序沒有用：client 的 stdio 會停在 `Not connected`，直到 client 重啟。

選用的 Roslyn DLL 版本（未在執行期驗證）：`Microsoft.CodeAnalysis.Common`、`Microsoft.CodeAnalysis.CSharp` 4.12.0，`System.Collections.Immutable`、`System.Reflection.Metadata` 8.0.0，`System.Runtime.CompilerServices.Unsafe` 6.0.0。

不經 MCP 的做法見 [Unity Pipeline CLI](unity-pipeline-cli-automation.md)；靜態檢查通過卻不能玩見 [產生的 2D 場景](generated-2d-scene-invisible-or-unplayable.md)。

私人細節：用 `qmd.sh --private` 搜尋「Unity validation」
