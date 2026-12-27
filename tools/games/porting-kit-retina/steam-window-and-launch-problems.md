---
title: "Porting Kit Steam: window ignores clicks, mmdevapi.dll assertion, Play does nothing, Cloud Out of Date"
scope: tools/games
status: active
updated: 2026-12-28
tags: [porting-kit, wine, steam, stage-manager, mmdevapi, steam-cloud, macos]
---

If `RetinaMode` was just changed, reboot macOS first: see [Retina fix](steam-unity-retina-fix.md).

## Steam renders but does not react to clicks

- **Stage Manager left the window warped or on a hidden Space.** Wine reports a normal rectangle, but macOS shows a small thumbnail and mouse routing is stale. Turn Stage Manager off. If the transform stays, make sure no game runs and Steam Cloud is in sync, then log out and in, and relaunch Steam.
- **The Friends & Chat window (`Lloyd`) holds the Win32 focus.** The store carousel keeps moving and macOS shows `Steam` in front, but the Win32 foreground window is `Lloyd`. Close Friends & Chat, check that Library reacts, and exit Steam normally so it remembers. Do not kill `steamwebhelper.exe`; one process can own both windows.

## `mmdevapi.dll` assertion when Steam shows a notification

```text
Assertion failed!  Program: C:\windows\system32\mmdevapi.dll
File: mmdevapi_private.h  Line: 67  Expression: !status
```

Wine 10.0's audio path fails when Steam's CEF audio helper plays the toast sound. It is not a Retina or graphics fault, and the game usually keeps running: check `Steam/logs/gameprocess_log.txt` and the save timestamps first. Fix: in the Windows Steam client, Settings → Notifications, turn off "Play a sound when a notification toast is displayed".

## Porting Kit "Play" does nothing

Watch for new processes while Play is pressed:

- **A Wine/game process appears:** the window is probably on another Space. Click its Dock icon or activate it with `osascript`.
- **No new process:** Porting Kit launched nothing. Open the `.app` directly. A wrapper copied from another one needs `pk_backup.wsi3` (JSON, `wsiVersion` 3.0, with the wrapper's `name`) at the app root.

**An app that dies when the launching command ends is not a crash.** Some coding-agent shells kill background children. Start the wrapper with `open`, then judge by the process, `Player.log` and a window capture.

## "Cloud Out of Date"

Do not choose "Play anyway". Keep both copies, back up the local save, close the game through its own UI, and wait until `cloud_log.txt` says `File is in sync` for every save file. Never force-quit the game, Steam or Wine while a save session may be active.

## References

[Same mmdevapi assertion on M5](https://github.com/orgs/Sikarugir-App/discussions/199) · [Windows unresponsive with Stage Manager](https://youtrack.jetbrains.com/projects/IDEA/issues/IDEA-363531/Intellij-with-MacOS-Stage-Manager)
