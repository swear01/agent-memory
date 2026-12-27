---
title: Unity WebGL 手動部署到 Cloudflare Pages：為什麼不自動部署、判斷線上版本、unityweb 沒有 Content-Encoding
scope: tools/unity
status: verified
updated: 2026-12-28
tags: [unity, webgl, cloudflare-pages, wrangler]
---

# Unity WebGL 手動部署到 Cloudflare Pages

## 為什麼不自動部署

- 需要有授權的 GUI Editor 才能 build 時，GitHub-hosted runner 做不到。public repo 掛 self-hosted runner，fork PR 可以帶自己的 workflow 在那台機器上執行，風險高。本機 build 後手動上傳較安全。

## 部署

- 從最新 `origin/main` 的全新 checkout build，部署前再 fetch 一次；落後就重 build，避免舊版蓋掉新版。`wrangler pages deploy` 帶 `--branch main --commit-hash <sha>`。
- `npx wrangler pages deployment list --project-name <project>` 的 Source 欄是線上 commit。已是同一個或更新的 commit 就略過。
- 判斷是否需要重發：`git diff --stat <live-commit> origin/main -- Assets Packages ProjectSettings`。只改 Editor 測試不影響 player。
- Wrangler 會在 checkout 留下未追蹤的 `.wrangler/`。
- `.unityweb` 會以 `application/vnd.unity`、沒有 `Content-Encoding` 送出，要開 Unity 的 Decompression Fallback；Brotli 加 fallback 可正常載入。
- 自訂網域：Wrangler 4.151 沒有 Pages 自訂網域指令，要走 Cloudflare API。`cloudflared tunnel route dns` 只能把 hostname 指到 tunnel，不能用來設 Pages 網域。

相關：[縮小 build 與載入測試](webgl-build-size-and-smoke-tests.md)、[殘留子程序](editor-cleanup-orphan-helpers.md)

私人細節：用 qmd.sh --private 搜尋「Cloudflare-Pages wrangler」
