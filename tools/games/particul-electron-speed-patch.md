---
title: Particul Electron renderer speed patch
scope: tools/games
status: active
updated: 2026-12-28
tags: [electron, chromium, webgpu, openspeedy, speedhack]
---

Notes for modding the Steam game Particul.

- **OpenSpeedy on Electron main leaves the game unchanged or one subsystem still slow.** Visible particles advance in Chromium's renderer via frame-step WGSL, JavaScript ticks drive autosellers, extractors and the month, and Plinko has its own compute and clock. Measure the actual renderer and each loop. The built-in speed-up only changes `monthLength`.
- **Extractor attempts many particles but output stays low.** Multiple writes to the same emitter cell before compute overwrite each other. Queue and bound same-cell spawns, interleaving each accepted write with a movement iteration. A command buffer per iteration caused renderer memory growth and a black canvas while the process stayed responsive, so check both the canvas and the working set.
- **Particle counters show zero or autosell seems unaccelerated.** Submit the count/render command buffer before calling `readBack()`. The count feeds the UI as well as `removeLastParticles`, so verify labels and resource movement separately.
- **Save stalls after acceleration or cloud import blocks startup.** The simulated month can schedule unawaited GPU full-buffer readback and IndexedDB writes faster than they finish. Throttle autosave by real time (5 s worked), verify local `saves/main` plus the particle blob, keep the original cloud files, and load verified local state before waiting for cloud import.
- **Marketplace patch passes static checks but slot/wheel still animate.** Locate the active component from the view; duplicate bundles exist and patching the wrong one has no effect. When removing presentation delays, preserve the weighted result, costs, callbacks and achievement side effects.

私人細節：私人庫 `profile/game-and-frontend-preferences.md`
