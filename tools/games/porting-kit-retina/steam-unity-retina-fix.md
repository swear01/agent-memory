---
title: "Porting Kit on macOS Retina: blurry Steam/Unity games, tiny UI, offset clicks"
scope: tools/games
status: active
updated: 2026-12-28
tags: [porting-kit, wine, retina, unity, steam, macos]
---

Tested with Porting Kit 7.0.2 (Wineskin 3.0.6_2), Apple M5, macOS 26.5. Related: [Steam window, sound and Play problems](steam-window-and-launch-problems.md), [DXMT and native full screen](wine-11-dxmt-and-native-fullscreen.md), [CJK fonts](wine-cjk-font-fallback.md).

## Steps

1. Quit Steam after Cloud sync and back up `<wrapper>.app/Contents/SharedSupport/prefix/user.reg`; never edit it while Wine runs. Set `RetinaMode`=`Y` (`REG_SZ`) under `HKCU\Software\Wine\Mac Driver`. On a CX26-based build the key was also needed under HKLM (`system.reg`).
2. If the UI is now tiny, set `LogPixels` to 192 in `HKCU\Control Panel\Desktop` and also in `HKCU\Software\Wine\Fonts`. On the CX26/DXMT build this has no effect, even in a fresh prefix: winemac hardcodes 96.
3. For a Unity game, open `HKCU\Software\<Company>\<Game>`, set the non-default `Screenmanager Resolution Use Native...` to 1 and delete the cached `Width`/`Height`, which override "Default Is Native Resolution".
4. **Fully reboot macOS.** Until then visible buttons cannot be clicked or clicks are offset. Restarting Steam, the wrapper or `wineboot` was not enough.
5. Start the game and check that Unity wrote back the full backing size (2940×1912 for a 1470×956 desktop). A game's own render scale or FSR is a separate setting.

## The setting looks right but has no effect

- **The section name lost its backslashes.** A script (for example Python `re.sub`) can leave `[SoftwareWineMac Driver]` or `[Control PanelDesktop]`. Wine ignores these, but `grep RetinaMode` still finds the value. On disk the separator is a double backslash: `[Control Panel\\Desktop]`.
- **Ask Wine what size it reports** with a tiny Win32 program. Retina mode works when `GetSystemMetrics` gives 1470×956 and `EnumDisplaySettings(ENUM_CURRENT_SETTINGS)` gives 2940×1912; if both give 1470×956 it is off. `dxdiag /t` printed no display section and proves nothing.
- **Check which display macOS has active.** The window can never exceed the active display's work area.
- `wine explorer /desktop=Default,2560x1440` made a probe report 2560×1440, but the Unity game kept its size.

## Unity 6 with a pinned window (Visual Maimai 1.3.1)

Unity 6 rewrites the cached size to its remembered window (1470×923 points). These failed: Screenmanager width/height, `boot.config`, patching `globalgamemanagers`, a Wine virtual desktop, `-screen-width/-screen-height`, `RetinaMode=N`.

When searching an assembly for a width to patch, 1470 is `BE 05 00 00` in little-endian, not `5E`. Check that a hit is really an API argument and not a branch operand or data outside a method body; `SetWindowPos` with `NOSIZE` ignores its size arguments. With no confirmed patch point, keep the original file.

What worked is supersampling, which Unity keeps: `Fullscreen mode` = 3, `Use Native` = 1, and both `Resolution Width/Height` and `Resolution Window Width/Height` = 5120/2880. The softness that remains comes from the 1x bitmap skins.

## References

[RetinaMode mouse position (WineHQ)](https://forum.winehq.org/viewtopic.php?t=38975) · [Unity cached resolution issue](https://issuetracker.unity3d.com/issues/default-resolution-for-standalone-build-is-not-correct-when-default-is-native-resolution-is-selected?page=1)
