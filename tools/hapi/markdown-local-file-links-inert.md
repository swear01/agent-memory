---
title: HAPI 的本機檔案連結有顏色卻不能點，與 Markdown 預覽的相對連結、圖片
scope: tools/hapi
status: active
updated: 2026-12-28
tags: [hapi, web, markdown, codex, file-link, preview, image, readFile]
---

# HAPI 的本機檔案連結與 Markdown 預覽

## 聊天裡的連結有顏色卻不能點

症狀：Codex 回覆裡的 local file link 顯示不同顏色，看得到目標檔案與行號，但無法點擊。以下讀自 upstream `2f72a8012`，沒有對到實際個案。

- `web/src/components/assistant-ui/markdown-text.tsx` 的 `InertMarkdownHref` 會產生有 hint 顏色、以原始 href 為 `title` 的 `span`，沒有 anchor。
- `web/src/lib/markdown-href-policy.ts` 的 `classifyNoSchemeHref` 只接受 session `metadata.path` 之內、副檔名在白名單的絕對路徑。工作目錄外或缺 metadata 的目標變 inert。
- 行號會被移除（`stripLineSuffix`），預覽頁不會定位到該行。
- tiann/hapi#1536 是另一個問題：可以點，但 session 離線時檔案 RPC 失敗。

## 檔案預覽的相對連結與圖片

[#2211](https://github.com/tiann/hapi/pull/2211)（已合併）讓預覽知道自己的檔案路徑（`MarkdownFileBaseContext`、`resolveMarkdownRelativePath()`），相對 `.md` 可點，圖片經 `api.readSessionFile` 轉成 `data:` URL。改這段時的坑：

- **CLI 的 `readFile` RPC 沒有大小上限**，回傳 base64 會撞 hub socket 約 48 MiB 上限。任何自動讀檔都要先看大小：web 沒有 stat API，用 `listSessionDirectory` 的 `size`。
- 先處理 `parseSessionPathHref`（`./sessions/<id>` 是合法的 session 引用），再當作檔案路徑。
- `useAppGoBack` 靠 `origin` 決定回 chat 還是 Files。從預覽跳到其他檔案時，沿用目前的 `origin`／`tab`／`query`，不要寫死 `origin=chat`。
- filePath 可能是絕對路徑，用 `..` 跳出時光靠 lexical root 檢查擋不住，要再用 session `metadata.path` 檢查。

私人細節：用 `qmd.sh --private` 搜尋「HAPI 取捨與畫面決定」。
