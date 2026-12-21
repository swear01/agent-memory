---
title: Verto Web 公開試玩：Cloudflare Pages 手動發布
scope: projects/verto
status: verified
updated: 2026-12-22
tags: [Verto, PHASE, Unity, WebGL, Cloudflare-Pages, wrangler, cloudflared]
---

## 為何不用 GitHub Pages 自動部署

- Verto 的 Unity Web build 需要有授權的 Unity 6000.6.7f1 GUI Editor + Pipeline（專案規定不得改用 `-batchmode`），GitHub-hosted runner 沒有。
- 唯一自動方案是 self-hosted Mac runner；但 public repo 掛 self-hosted runner 時，fork PR 可以帶自己的 workflow 在 Mac 上執行（repo 預設 fork 核准政策只到 `first_time_contributors`）。安裝 runner（LaunchAgent）也被 auto mode classifier 以 Unauthorized Persistence 擋下。
- 使用者選擇本地 build 後手動上傳 Cloudflare Pages；GitHub 不會部署。

## 發布規則

- 合併會改到遊戲（`Assets/`、`Packages/`、`ProjectSettings/`）的 PR 後，由合併的 session 在最新 `origin/main` 的全新 checkout 跑 `BuildWeb.py`、帶 `--commit-hash` 部署，再對線上跑 `WebLoadSmoke.cjs`。（專案規則 `AGENTS.md`，`CLAUDE.md` 是它的 symlink。）
- `npx wrangler pages deployment list --project-name verto` 的 Source 欄就是線上 commit；已是同一或更新的 commit 就略過。
- 從最新 `origin/main` 的 checkout 部署並帶 `--commit-hash`，避免舊 build 蓋掉新 build。Wrangler 會在 checkout 留下未追蹤的 `.wrangler/` 快取。
- build 期間 `main` 可能又前進，部署前再 fetch；落後就重 build 最新 `main`。
- 只改 `Assets/**/Tests/Editor/` 的合併不改 player build，不需重新發布；以 `git diff --stat <live-commit> origin/main -- Assets Packages ProjectSettings` 確認。

## 發布指令與網域

- 專案 `verto`，`*.pages.dev` 名稱為 `verto-6h5.pages.dev`；自訂網域 `https://verto.5334601.xyz/`，HTTP 自動 301 到 HTTPS。
- 發布：`npx wrangler pages deploy Builds/Web --project-name verto --branch main`，再跑 `node Verification/WebLoadSmoke.cjs https://verto.5334601.xyz/`。需先 `npx wrangler login`（瀏覽器 OAuth，使用者授權）。
- Wrangler 4.151 沒有 Pages 自訂網域指令。可行做法：用 Wrangler OAuth token（`~/Library/Preferences/.wrangler/config/default.toml` 的 `oauth_token`，有 `pages:write`）`POST /accounts/<account>/pages/projects/verto/domains {"name": "<host>"}`；再用 `cloudflared` 登入憑證 `~/.cloudflared/cert.pem`（base64 JSON：`accountID`／`zoneID`／`apiToken`）建 proxied CNAME `<host>` → `<project>.pages.dev`。cert 的 accountID 與 Pages 帳號相同。讀這兩個 token 需使用者明確同意，否則 classifier 會以 Credential Exploration 擋下。
- `cloudflared tunnel route dns` 只能把 hostname CNAME 到 tunnel，不能用來設 Pages 網域。
- Pages 單檔上限 25 MiB。`.unityweb` 以 `content-type: application/vnd.unity`、無 `Content-Encoding` 送出，靠 Unity decompression fallback 在 JS 解壓；Brotli + fallback 可正常載入。

## 發布 build 的實務

- 發布用 worktree：`git worktree add --detach <path> origin/main`，`cp -cR` 主 checkout 的 `Library`，以 `open -g -j -n -a .../Unity.app --args -projectPath <path>` 背景開 Editor；完整 `BuildWeb.py` 約 9 分鐘。
- Web build 會重新序列化 `Assets/DefaultVolumeProfile.asset`、`Assets/Settings/UniversalRP.asset`、`Assets/UniversalRenderPipelineGlobalSettings.asset`；一次性 checkout 裡直接還原，不要 commit。
- WebGL build 結束後若 Editor 已關，`Emscripten/node/node .../websockify.js` 可能殘留並讓 Dock 顯示「Unity 正在背景中執行」，直接結束該 node 行程即可。
- 縮小 build 的設定與檢查見同目錄的 build-size 筆記；smoke 的檢查陷阱見同目錄的 load-smoke 筆記。
