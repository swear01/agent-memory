---
title: Unity WebGPU 網頁版在 itch.io 的相容性、中文字型與效能
scope: tools/itch
tool: Unity
status: active
created: 2026-10-20
updated: 2026-12-22
tags: [Unity, WebGPU, WebGL2, itch.io, IMGUI, font, devicePixelRatio, Playwright]
---

# Unity WebGPU 網頁版在 itch.io 的相容性、中文字型與效能

- 症狀：shader 用 StructuredBuffer 時 WebGL2 無法執行。Graphics API 只放 `WebGPU`（Unity 6.x）。目前只有桌面 Chrome／Edge 與 Safari 26+ 能跑。
- 症狀：網頁版沒有系統中文字型，IMGUI 的中文會消失。做法：把 OFL 字型子集（`pyftsubset --text-file=`）放進 `Resources`，並設 `GUI.skin.font`。macOS 內建的 STHeiti 不能散布。
- 效能：在 index.html 的 `createUnityInstance` 前插入 `config.devicePixelRatio = 1;`，Retina 螢幕的像素量會少四倍。
- 量效能不要用隱藏的 browser pane，會降到 1 fps。改用 headless Playwright + Chromium（`--enable-unsafe-webgpu --ignore-gpu-blocklist`），看 console 的 `Unity WebGPU:` 與遊戲自己印的 frame time。
