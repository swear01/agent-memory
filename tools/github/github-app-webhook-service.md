---
title: "自架 GitHub App：partial clone 後沒有檔案、review 看似沒有留言、同一問題重貼"
scope: tools/github
status: active
updated: 2026-12-28
tags: [github-app, webhook, installation-token, partial-clone, code-review]
---

# 自架 GitHub App 的實際行為

以下都是接上真的 GitHub 之後才出現，之前的 mock 測試全綠。

- **處理 `pull_request` 時讀 `installation.account.login` 當掉。** 這類事件的 `installation` 只有 `id` 和 `node_id`，改用 `repository.owner`。
- **partial clone 後，工具說沒有檔案可看。** 用 `--filter=blob:none` 時，之後每個 git 子程序都可能再抓檔案，只給 clone 那一步認證就抓不到。用 `GIT_CONFIG_COUNT` 這組環境變數傳給整個程序樹，token 也不會出現在命令列。Git 端點要 basic auth（使用者名稱 `x-access-token`），`Bearer` 會失敗。
- **建立 review 後以為沒有留言。** `createReview` 的回應不含 `comments`，要再呼叫 `listCommentsForReview`。
- **同一個問題每次 push 都重貼。** 模型每次寫法差很多，文字相似度只有 0.22–0.35。用位置重疊加類別判斷重複。
- **改 webhook 網址不用開網頁。** 用 App JWT 呼叫 `PATCH /app/hook/config`。建立 App 本身仍要在瀏覽器確認。
- 先回 200 再於背景工作的設計，不適合只在請求期間給 CPU 的平台。

私人細節：用 `qmd.sh --private` 搜尋「github app webhook service」。
