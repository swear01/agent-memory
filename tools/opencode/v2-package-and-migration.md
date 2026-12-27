---
title: "OpenCode 裝到舊版：opencode-ai 停在 1.19.6，第 2 版是 @opencode/cli"
scope: tools/opencode
status: active
updated: 2026-12-28
tags: [opencode, npm, install, migration, permissions, headless]
---

# OpenCode 裝到舊版：套件改名與第 2 版差異

- 症狀：`npm i -g opencode-ai` 正常裝完，版本卻是 `1.19.6`（2026-11-17），看起來像最新版。原因是第 2 版換了套件名，舊套件不再更新。
- 安裝第 2 版用 `npm i -g @opencode/cli`，或 GitHub `anomalyco/opencode` 的 release 檔。Homebrew 的 `opencode` 也是第 2 版，但可能落後幾版。兩版都用 `opencode` 這個指令，先移除第 1 版。
- 檢查：`opencode --version` 要是 2.x；`npm view opencode-ai version` 和 `npm view @opencode/cli version` 對照。
- `opencode-native` 是 Rust 寫的終端介面（2026-12 仍是預覽），內附同一個第 2 版伺服器。只跑 `opencode serve` 時，換成它不會讓伺服器變輕。

## 從第 1 版搬過來要注意

- **權限預設變寬**：第 2 版預設允許讀專案外的路徑（`external_directory`）。要維持限制，在 `permissions` 明確寫 `{ "action": "external_directory", "resource": "*", "effect": "deny" }`（或 `ask`），並實際讀一個專案外的檔案確認被擋。
- `permission`（物件）改成有順序的 `permissions`（陣列）；`bash` 改叫 `shell`、`task` 改叫 `subagent`、`write` 和 `patch` 併入 `edit`；`agent` 改成 `agents`。舊設定仍能讀，但同一個項目不要混用兩種寫法。
- 外掛和伺服器 API 不相容，要改寫；其他設定可以之後再轉。
- 官方說明：<https://opencode.ai/docs/migrate-v1.md>。以上差異取自官方文件和 npm，權限行為沒有另外實測。

## 免費模型

- 第 1 版已不支援免費模型，`Free usage limit reached` 可能只是版本太舊，先換第 2 版（[官方彙整](https://github.com/anomalyco/opencode/issues/59387)）。
- 額度按天算。錯誤畫面顯示的恢復時間換算後是 00:00 UTC，官方文件沒寫時間和數量，也有人回報到點仍沒恢復。回應裡的「一小時後再試」不可信；用完就停到隔天，不要一直重試。
- `deepseek-v4.1-flash-free` 的 context 是 200,000，不是 1M（models.dev）。
- 免費不等於會拿資料去訓練，每個模型不同，用前查 [Zen 的 Privacy 段落](https://opencode.ai/docs/zen.md)。
