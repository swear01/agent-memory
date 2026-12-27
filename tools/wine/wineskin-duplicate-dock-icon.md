---
title: Wineskin wrapper shows two Dock icons on macOS (NSBGOnly)
scope: tools/wine
status: active
confidence: high
updated: 2026-12-28
tags:
  - macos
  - wineskin
  - porting-kit
  - wine
  - dock
  - google-drive
---

# Two Dock entries for one Wineskin app

Cause: the outer `Info.plist` lacks the `NSBGOnly` key that a Porting Kit master wrapper has. Both wrappers use the same launcher binary.

Fix: back up the plist, add the key, then fully quit and reopen the app.

```xml
<key>NSBGOnly</key>
<string>1</string>
```

Check: only the Wine application remains in the Dock and its window renders normally.

- `NSBGOnly` is a legacy key, but it still worked in the 2026-08 test (Visual Maimai wrapper). Move to `LSBackgroundOnly` only if a later macOS stops honouring it.
- Do not patch or replace `winemac.so`, and do not swap a normal Wine driver into a CrossOver/Konyak/DXMT runtime: ABI and graphics compatibility are at risk.

# Google Drive from inside Wine

Google Drive lives under macOS CloudStorage, not at a legacy mounted-drive path. With Full Disk Access on the launcher, Wine could list that directory; `wineserver` did not need its own grant.

- Symptom without the grant: the file picker shows the Drive folder under `~/Library/CloudStorage/`, but opening it shows an empty folder and no error.
- The macOS log says `Sandbox: wineserver deny(1) file-read-data`. That name suggests granting the inner binary; grant the outer wrapper app instead.
- An agent cannot finish this alone: adding the entry asks for the login password or Touch ID, and `osascript` UI scripting fails with `-25211` without the Accessibility permission.
