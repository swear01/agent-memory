---
title: Codex local file links 在 HAPI 有顏色但無法點擊，待實例再查
scope: tools/hapi
status: deferred
updated: 2026-12-22
---

## 使用者決定

使用者回報 Codex 回覆的 local file link 在 HAPI 顯示不同顏色，可看到目標檔案與行號，但無法點擊；與其 Codex 原生使用經驗不同。暫時找不到實例，使用者要求先記住，等下次抱怨再處理。不要主動修正、開 issue 或部署。使用者提出可能是模型自己的 bug；這不是已確認的根因。

## 程式行為（非個案診斷）

以 HAPI checkout（HEAD `2f72a8012`）檢查：

- `web/src/components/assistant-ui/markdown-text.tsx` 的 `InertMarkdownHref` 產生帶原始 href 作為 `title`、有 hint 顏色的 `span`，沒有可點擊 anchor。因此可保留檔案／行號提示卻無法點擊。尚未確認使用者那筆引用走此分支。
- `web/src/lib/markdown-href-policy.ts` 的 `classifyNoSchemeHref` 只接受 session `metadata.path` 內且副檔名在白名單的絕對路徑；工作目錄外或缺少 metadata 的目標變 inert。
- `stripLineSuffix`、fragment 處理會移除行號；`FilePathAnchor` 只把檔案 path 與 origin 傳給預覽頁，沒有傳行號定位。
- 相關 upstream：tiann/hapi issue #1536（可點但離線 session 的檔案 RPC 失敗，調查時仍為 open）與本次描述不同。
- 測試指令：`bun run --cwd web test src/lib/markdown-href-policy.test.ts src/lib/remark-file-path-links.test.ts src/components/assistant-ui/markdown-a.test.tsx`。測試中 jsdom 會顯示不支援 navigation 的訊息。
- 尚未驗證實際部署版或瀏覽器中的個案。

## 下次續查

- 先取得實際訊息的原始 Markdown、完整 link target（含行號）、session 工作目錄與使用介面。
- 若提供 HAPI session 連結，用 `inspect_peer` 取得上下文。
- 檢查 DOM：是帶 title 的 inert span、href 被 sanitizer 清空的 anchor，還是真正 anchor 點擊失敗。
- 對照當時部署版本，區分模型格式錯誤、HAPI parser／policy、點擊處理與行號定位缺口。
- 不要直接斷言是模型 bug 或工作目錄限制。
