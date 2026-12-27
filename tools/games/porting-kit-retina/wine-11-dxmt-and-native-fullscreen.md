---
title: "Wine 11.13 with game-local DXMT: black Steam window, winemac bridge patch, native full screen"
scope: tools/games
status: active
updated: 2026-12-28
tags: [wine, dxmt, dxvk, winemac, steam-cef, unity, fullscreen, macos]
---

Tested with Wine Staging 11.13 (x86_64), Feed the Reactor (Unity 2020.3), Apple M5.

## Split Steam and the game

- **Replacing the prefix's `system32` D3D files with DXMT gives a black or frozen Steam window**, because Steam CEF takes the same Metal path. Keep Steam on the prefix's DXVK with `--in-process-gpu` (it can use about one CPU core), and put DXMT's `d3d11.dll`, `dxgi.dll`, `d3d10core.dll` and `winemetal.dll` beside the game executable only.
- In a prefix without Steam, prefix-wide DXMT with native overrides works.
- `winemetal.so` and its dylibs go in a runtime library directory the wrapper can load. Keep the build's install names and check them with `otool -L`.

## Why stock Wine 11.13 is not enough

This DXMT build needs the older winemac table exported as `_macdrv_functions`, which 11.13 does not export, and its client-surface layout changed. [`wine-11.13-dxmt-bridge.patch`](wine-11.13-dxmt-bridge.patch) exports the table, exposes a client surface, keeps it alive with the Metal view, and updates it in `sync_window_position()`. Without the last part DXMT draws against old bounds: a strip at the top and offset clicks after a resize or full screen.

The patch fits tag `wine-11.13` (`6eb2e4c32cc9e271856146df11ed3a5c2cf29234`) and this DXMT ABI, x86_64 only. Recheck both for any other release.

1. Close the game and Steam, wait for Cloud sync, and back up the save, `user.reg`, the original `winemac.so` and the game DLLs. Never swap files while Wine runs.
2. In the Wine source root run `patch -p1 < wine-11.13-dxmt-bridge.patch`. Build with the same SDK, deployment target and dependencies as the wrapper engine.
3. Check the export and sign the result:

   ```bash
   objdump --macho --exports-trie winemac.so | grep ' _macdrv_functions$'
   install_name_tool -id winemac.so winemac.so
   codesign -s - -f winemac.so
   ```

4. Replace only the wrapper's x86_64 Unix `winemac.so`.

## Check that the game really uses DXMT

- `Player.log` reports Direct3D 11 and the Apple GPU, DXMT creates `shaders_320.db` under `$(dirname "$TMPDIR")/C/dxmt`, and the old `.dxvk-cache` timestamp does not change.
- `winediag:wined3d_adapter_create Using the Vulkan renderer` means DXMT is not in use.

## Full screen and flicker

- Keep Unity windowed (`Screenmanager Fullscreen mode` = 3) and use the green button. macOS then gives the window its own Space.
- If the green button only zooms, restore the window first. It must be resizable, not maximized, and not a utility or child window.
- Verify: no gray strip on top, hover highlights the button under the cursor, and clicks land on it.
- Flicker stopped when the game's own VSync was turned off. Do not add a DXMT frame cap while it is stable.

Retina mode and Unity's cached resolution: [Retina fix](steam-unity-retina-fix.md).
