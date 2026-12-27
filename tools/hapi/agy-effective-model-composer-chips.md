---
title: HAPI 顯示的 model／effort／mode 和 agent 實際不同：按鈕不見、Effort not found、Invalid mode
scope: tools/hapi
status: active
updated: 2026-12-28
tags: [hapi, model, effort, mode, composer, model-picker, acp, agy, opencode, copilot, subagent]
---

# HAPI 顯示的 model／effort／mode 和 agent 實際不同

共同原則：畫面只顯示 agent 確認過的值。使用者要求的值、啟動參數、session metadata 都不是證據。

## Composer 沒有 model／effort 按鈕，只剩齒輪

- 原因：按鈕只在 hub 上 session 的 `model`（和 effort）非 null 時顯示，web 不分 agent。使用者沒指定模型、launcher 又不回寫時就是 null。agy 在 [#2868](https://github.com/tiann/hapi/pull/2868) 前是這樣。
- 先查再改 web：`GET /api/sessions/<id>` 的 `model`／`effort`，對照 `round-summary` 訊息的 `model`。Inactive 也會讓部分 agent 的按鈕消失，要和同狀態的 Claude session 比。
- 修法：把 backend 回報的模型寫進 launcher 自己的選擇狀態（agy 是 `runAgy` 的 `sessionModel`）。只改 session 物件，下次設定同步又會蓋回 null。只指定 effort 時，採用回報模型的 base，effort 後綴才不會遺失。
- 看實際畫面可用 Playwright 開 `/#token=<CLI_API_TOKEN>`；token 從環境讀，不要印出。

## `Effort not found`（OpenCode）

- 原因：web 硬編 effort 清單，CLI 直接轉送。清單要來自 ACP 對該 model／session 回報的 `thought_level` options。
- 退回其他支援值時，等 ACP 成功後同步實際值；失敗就把畫面還原。沒有 `session/set_config_option` 時，明確停用即時切換。
- 只有設計與程式片段，沒有端到端證據。

## 切換 mode 沒效果，或合法的 mode 也不能切（Copilot ACP）

- 不要把 Interactive 做成只改 HAPI 狀態的 no-op：backend 會留在舊 mode。
- `Invalid mode` 只代表那一個值被拒，不代表不支援 `set_mode`；把它當成能力不存在會永久擋掉後續合法的 mode。
- 依 agent 公布的 mode 做映射，backend 切換成功才同步。當時 Copilot 的 Interactive 對應 `agent`，不能套到其他 provider。

## 啟動時 effort 被拒

`set_model` 與 `set_thinking_level` 用 mutex 只能避免重疊，不保證 model 先設定。effort 的合法值依賴 model 時，要明確等 model 完成再設 effort（未驗證）。

## Subagent 的模型

Tool 的 `input.model` 只證明請求。沒有 child 回報的執行紀錄就不標示模型，也不要拿父 session 的模型代替。
