---
title: Astro 靜態站：點導覽沒反應、切頁閃白、CSS 規則被吞與 sitemap 沒輸出
scope: tools/browser
status: active
updated: 2026-12-28
tags: [astro, clientrouter, view-transitions, critical-css, sitemap, opencc, static-site]
---

# Astro 靜態站的導覽與首次繪製

在 Astro 5 的雙語靜態站上遇到，都用真實瀏覽器重現並確認修好。

- **頁面還在切換時點別的 tab，點擊直接消失。** `ClientRouter` 轉場開始後約 80 ms 內的第二次點擊無效。把 `::view-transition` 動畫設成 `none` 沒用；在 `astro:before-swap` 呼叫 `viewTransition.skipTransition()` 才有效。
- **點擊不遺失了，仍覺得卡。** router 先抓新頁再換 DOM，按下後約 370 ms 畫面不變。每個路由本來就是完整 HTML 時，拿掉 `ClientRouter` 改用整頁導航，再 `prefetch` 各導覽頁。只聽 `astro:page-load` 的 script 要先補自己的初始呼叫。
- **改成整頁導航後切頁閃白。** 內聯少量關鍵 CSS 可解，但不要內聯 `body` 背景，它會蓋掉外部 CSS。

## 建置不報錯，結果卻是壞的

- **桌面圖示忽然變超大，手機正常。** 規則提早閉合，後面的孤兒宣告讓瀏覽器連下一條規則一起丟掉。先看建置後的 CSS，不要先調尺寸。
- **sitemap 沒有輸出。** `defineConfig(({mode}) => …)` 的函式寫法讓 sitemap integration 拿不到 `site`；改成靜態物件、從 `process.env` 取網址。換版本後先重測。
- **本機每個路由都回首頁內容。** 是 `npx serve` 的 fallback，改用 `python3 -m http.server`。
- **從簡體模板轉繁體。** script 裡的按鈕文字和 SC 字型也要改。OpenCC 會把正確的繁體字標成待轉，要逐項看。


私人細節：用 `qmd.sh --private` 搜尋「astro static navigation and first paint」。
