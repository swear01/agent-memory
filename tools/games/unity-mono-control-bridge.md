---
title: Unity Mono game control bridge, with Click Mage 1.5.1 details
scope: tools/games
status: active
updated: 2026-12-28
tags: [unity, mono, modding, automation, click-mage]
---

# Unity Mono game control bridge

Lessons from adding a control bridge to a single-player Unity Mono game (Click Mage v1.5.1, Unity 6000.2.7f2, `ClickMage_Data/Managed/_GameAssembly.dll`).

## Hooking input

- Run the bridge from the game's own input update (`PlayerInputManager.Update` here) and substitute world coordinates where the stock click, collect and drop code looks up the cursor. Stock levels, registries, hand and storage rules then still apply.
- Check capacity immediately before each item is registered, not only at method entry. In `PlayerCollect.CollectResources`, stock code calls `SpawnedResourceManager.MoveResourceToHand` before `AddToHand` tests the capacity, so a later item in the same overlap loop is moved in the registry after the hand fills. Let the manual path through unchanged.

## Speed

- OpenSpeedy and Unity `Time.timeScale` both accelerate the same gameplay. Turn off the per-game OpenSpeedy toggle before measuring Unity-only acceleration, and compare the in-game clock with an independent wall clock.
- Saves made under OpenSpeedy can carry future timestamps, so Continue may open an older campaign. Pick the save from the Load menu and check progress after loading.

## Reading state

- An emptied Click Mage chest can keep its old resource label, and a new one reports wood (enum value 0). Use the saved item count. A stock StorageBuilding holds 100 matching items.
- `FullScreenWindow` can run at the monitor's native resolution even when Windows reports a smaller scaled desktop.