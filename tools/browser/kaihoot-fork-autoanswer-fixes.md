---
title: kAIhoot fork（swear01/kAIhoot）自動作答修補與實機協定
scope: tools/browser
status: active
created: 2026-11-30
updated: 2026-12-22
tags: [kahoot, kaihoot, websocket, browser-extension, auto-answer]
---

# kAIhoot fork（swear01/kAIhoot）自動作答修補與實機協定

fork 自 `Gavri-dev/kAIhoot` v3.5.0。Canonical fork 維護於 GitHub `swear01/kAIhoot`，本機 Brave 載入位置 `<home>/Downloads/kAIhoot`，與 `API · openai hapi` 憑證搭配。

## 功能與觸發邊界

- 下拉選單保留各線最新模型，並透過 `upgradeModelId()` 自動將 `gpt-6-sol`、`gpt-6.1-sol`、`gpt-6-astra`、`gpt-5.6-*` 升至對應新版。popup 內含 `Fast mode`（`service_tier: "priority"`）開關。
- `kAIhoot` 透過 `injected.js` 攔截 WebSocket 運作；`/solo` 單人局無 WebSocket（`ws_count = 0`），不適用 WebSocket 觸發。
- 未登入從 `play.kahoot.it` 開局時，部分測驗會跳 `allow_guest=0` 的 `login-signup-no-guest` 登入牆。

## 繁中自動提交

- 症狀：繁中版 Kahoot（按鈕為 `提交`）的多選與簡答題無法自動送出。
- 原因：`content.js` 的 `clickSubmitButton()` 與 `injected.js` 的 `findSubmitButton()` 原版僅比對英文 `submit / confirm / done / check`。
- 修法：補入 `提交 / 送出 / 確認`，並於 `fireMultiClick()` 先檢查 `aria-pressed !== "true"` 再點提交。

## 多選題與解析

- `answerMultiSelect()` 原設 `maxTokens: 120`，易被 reasoning 耗盡而退回單選 fallback。已改為 `maxTokens: 1000`（含重試與 Vision 多選）。
- `parseMultiSelectResponse()` 原僅認冒號，且會將 `1. NO` 誤抓為 YES。已改為支援 `: / . / ) / -`、Markdown 粗體與 `NO` 否定過濾。
- `fuzzyScore()` 的單 token 中文子字串比對已修正。

## 設計決定（使用者明講）

答案以偽造的 WebSocket 封包為準，Kahoot 頁面只負責同步顯示已送出的狀態。不要改成「操作頁面再按按鈕」當主要送出方式，也不要重構，只做小改。使用者說「統一」「沒同步」時，先原話確認指的是畫面顯示，不要自行擴大成改架構。

## 實機驗過的協定

- 私人場、手動送封包：作答封包是 `/service/controller`、`data.id: 45`，`content` 為 `{"type":"quiz","choice":2,"questionIndex":0}` 或 `{"type":"slider","choice":1945,"questionIndex":3}`。伺服器回覆是同一個訊息 `id`、`channel: "/service/controller"`、`successful: true`。
- 同一題先到的作答封包才算數。後到的也會回 `successful: true`，但不改答案也不改分數。所以「先送封包、再點按鈕讓頁面進到已傳送答案」不會變成另一個答案，不需要擋頁面自己送的第二個封包。
- 簡答題（`open_ended`）的封包形狀沒抓到，仍只走頁面輸入。

## 排序題（jumble）

- 模型回自由文字時常用「→」或逗號把整句選項串起來。`computeTileOrder` 要求完全等於選項相接，否則回 `null`，狀態停在 `Can't map answer to tiles`。
- 修法：prompt 把選項編號，要模型只回順序（如 `2,4,1,3`），答案再從選項本身組回。
- `computeTileOrder` 有三份副本（`scripts/core/matching.js`、`scripts/content-matching.js`、`scripts/injected.js`），必須一起改。第一輪比對只能去掉空白；去掉連字號會讓只有 `-` 的選項消失。

## 驗證

- `npm run test:browser` 用 headless Chromium 把擴充功能真正的 content／page script 載進模擬的 Kahoot 頁面（模擬 WebSocket、繁中 DOM）。斷言看模擬伺服器收到的封包與頁面記錄到的點擊，不看擴充功能自己的狀態文字。`--scripts <另一個 checkout>/scripts` 可拿同一套測試去跑舊版對照。
- 要連真實模型時用 `vault run OPENAI_API_KEY='API · openai hapi' -- node tests/browser/run.mjs --real-model --only real`。排序題這類問題出在真實模型回覆的格式，假回覆測不出來。
- 判讀實機實驗畫面：實驗用的 Chromium 會開第二個陪跑玩家，整場不作答，畫面是「時間到」、0 分。先查封包紀錄裡各玩家送出的作答封包數，再判斷是不是擴充功能沒答。

## 未驗證

- 擴充功能本身沒有在 Brave 的真實遊戲裡跑過；多選、簡答、圖釘只在模擬頁面測過。
- 圖釘的 `Pin: auto-place` 預設關閉，預設只顯示建議位置、不送出。

## 上游回饋

- 目標為 `Gavri-dev/kAIhoot` 的 PR，來源分支 `swear01:upstream-auto-answer-fixes`，從 `upstream/main` 切出，不含 fork 專屬的模型清單、Fast mode、繁中修改。
- 使用者同意只發一個 PR，把各 bug 的重現寫進說明，不另開多則 issue。公開發出前先給使用者看草稿並取得同意。
