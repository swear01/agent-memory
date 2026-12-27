---
title: HAPI web 的 hover、觸控與 build 陷阱：停用按鈕仍變色、長按觸發兩次、won't be precached
scope: tools/hapi
status: active
updated: 2026-12-28
tags: [hapi, web, tailwind, hover, touch, long-press, pwa, build]
---

# HAPI web 的 hover、觸控與 build 陷阱

## 停用的按鈕滑上去仍變色

- 不要逐一改成 `enabled:hover:`。在 `web/src/index.css` 用 `@custom-variant hover` 排除 `:disabled` 與 `[aria-disabled="true"]`，並包在 `:where()` 裡維持 specificity，見 [#3152](https://github.com/tiann/hapi/pull/3152)。已有這段定義時直接寫 `hover:`。
- 驗證：jsdom 不套用 hover。比對前後產生的 CSS，只應多出這個條件；再用 Chromium 滑過可按、`disabled`、`aria-disabled` 三種按鈕。

## 觸控與長按

- **按鈕在手機上消失。** 只在 hover 時顯示的按鈕，觸控裝置要常駐顯示（[#2819](https://github.com/tiann/hapi/pull/2819)）。
- 列的點擊要經過 `useLongPress`；另掛原生 `onClick` 會在長按後又觸發一次。Hook 也要處理單獨的 `click`，並在已完成的按壓後抑制緊接的原生 click。
- 右鍵的 `mouseUp` 會被當成短按。`button !== 0` 就返回；測試要依序送 `mouseDown`、`mouseUp`（button 2）、`contextMenu`，只測 `contextMenu` 抓不到。

## Web build 因 PWA precache 上限失敗

- 症狀：`assets/index-*.js is … MB, and won't be precached`，`bun run build` 以 code 1 結束。
- 原因：主 bundle 超過 `web/vite.config.ts` 的 `maximumFileSizeToCacheInBytes`。先在未修改的 base 上 build，確認是不是自己的改動造成。
- 一般 PR 的 CI 不一定會抓到，發版前要先實際 build 一次 web。
