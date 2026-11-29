---
title: Godot 4 runtime translations need a table for the source language too
scope: tools/games; Godot 4.x projects that build Translation objects in code
status: active
updated: 2026-11-29
---

- **Trigger:** source-language strings are the message ids (e.g. Chinese), and only an `en` `Translation` is registered with `TranslationServer.add_translation`. After `TranslationServer.set_locale("zh_TW")` the game still shows English.
- **Cause:** a locale with no registered table falls back to the project fallback locale, which defaults to `en`. So `tr()` and `TranslationServer.translate()` return the English text instead of the id.
- **Action:** also register an identity table for the source language: a `Translation` with `locale = "zh"` and `add_message(id, id)` for every id. Building the tables in GDScript avoids the CSV import step, which a `--path` run without the editor would not perform.
- **Verification (Ascend/Vanish, Godot 4.7.2, PR swear01/game_per_week#34):** `tests/hud.gd` switches to `en` and back to `zh_TW` and checks the series title. It failed before the identity table was added and passed after.
- **Related:** Control `text` is auto-translated (`auto_translate_mode` inherit). Calling `tr()` yourself first is harmless, because the English result has no entry and comes back unchanged. Font-fitting code that measures `label.text` must measure the translated string, so call `tr()` explicitly.
