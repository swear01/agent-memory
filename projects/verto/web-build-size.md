---
title: Verto Unity 6000.6.7f1 WebGL build 縮小設定與檢查
scope: projects/verto
status: verified
updated: 2026-12-22
tags: [Verto, Unity, WebGL, build-size, IL2CPP, Brotli]
---

- 最終採用 High stripping、IL2CPP OptimizeSize、DiskSize LTO、gzip；再加 Brotli 並移除 visualscripting／timeline／multiplayer.center／collab-proxy 時，wasm 壓縮後約 7.56 MB（data 約 2.27 MB）。未加 Brotli 前約 9.99 MB。
- 只開 DiskSizeLTO 的單項 build 約 79 分鐘。
- Web code optimization 存在 Editor 的 `UnityEditor.WebGL.UserBuildSettings.codeOptimization`（不在 git 追蹤的設定裡），所以 `Verification/BuildWeb.py` 每次 build 前設定 `WasmCodeOptimization.DiskSize`，並檢查 strip／IL2CPP／compression／fallback／optimization，結果存 `TestResults/Web/size.json`，不符就失敗。
- Brotli 讓 `Web.loader.js` 從 48 KB 變 118 KB（內含 fallback decoder），但總量大幅下降。
- `Hidden/CoreSRP/CoreCopy`、`Hidden/Universal/HDRDebugView` 的 "shader is not supported on this GPU" log 在縮小前的舊 build 就有，不是 stripping 造成。
