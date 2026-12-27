---
title: "Wine on macOS shows boxes for Simplified Chinese, Japanese or Korean in dialogs"
scope: tools/games
status: active
updated: 2026-12-28
tags: [wine, porting-kit, cjk, fonts, FontSubstitutes, macos]
---

**Symptom.** In Explorer and file dialogs, Traditional Chinese, Cyrillic and Vietnamese are fine, but Simplified Chinese, kana and Korean are boxes.

**Cause.** Wine's GDI fallback resolved every CJK family name (`Segoe UI`, `MS Shell Dlg`, `SimSun`, `MS Gothic`, `Microsoft JhengHei`, …) to Apple LiSung, which only covers Traditional Chinese.

**Fix.** In `HKLM\Software\Microsoft\Windows NT\CurrentVersion\FontSubstitutes`, map those names (`Segoe UI`, `MS Shell Dlg`, `MS Shell Dlg 2`, `SimSun`, `PMingLiU`, `MS Gothic`, `MS UI Gothic`, `Microsoft JhengHei`, `Microsoft YaHei`, `Yu Gothic UI` and other CJK names in use) to a full-coverage font such as `Noto Sans CJK TC` in `~/Library/Fonts`. Restart the wrapper; only new processes pick it up.

**Check.** A Win32 `GetGlyphIndicesW` test finds 简, あ and 한 through `Segoe UI`, and Explorer lists such file names correctly.

Small dialog text is a separate limit: on the CX26/DXMT build `LogPixels` does not change it, see [Retina fix](steam-unity-retina-fix.md).
