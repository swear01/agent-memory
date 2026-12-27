---
title: "NeoForge storage mods: slow craftable page, server stalls, and recipe plans that throw"
scope: tools/games
status: active
updated: 2026-12-28
tags: [minecraft, neoforge, recipe, cache, gui]
---

For a storage or autocrafting menu that shows what can be crafted now.

## When the craftable page is slow

Symptom: with about 10,000 recipes the page took seconds to open, the log showed stalls of up to 45 s, and "Saving world" seemed to hang. The save took 1.9 s; the rest was tick backlog. Building the index was never the main cost.

Causes: machines produced energy every tick, each change fired the storage listener, and the listener rebuilt the whole list; each machine also copied the full resource table every tick.

- Listeners only mark the list dirty. Rebuild it for an energy change only when the change crosses the next craftable threshold. Refresh the selected recipe's preview separately.
- Commit the work of all machines once per tick.
- Share one reload-scoped index between menus; each menu caches only the visible slots.
- Prefetch on the first server tick after the menu opens, so the click only swaps a ready snapshot. Report the prefetch time separately, or the switch time hides the cost.
- Everything that changes the result belongs in the cache key (a "use player inventory" toggle was missed once).

With all of this, a page switch took about 0.3 ms p95 and the prefetch 80 to 180 ms (server side, 10,890 recipes).

## Heap against first-open latency

- Permanent caches of every resolved match and variant list pushed the index past 8 MiB. Release them once the menu has built its presentation.
- Clearing all recipe-family caches right after the prewarm also saves heap, but the first open may then plan everything again (61 ms and 235 ms were traced to this; a later run measured 37 ms). Measure both numbers after any cache change.
- Look for repeated work before raising a limit. Rebuilding a recipe contract calls `ingredient.getItems()`, which is expensive; a fast path for recipes with a finished typed plan helped most.

## Building a plan from another mod's recipe

- `ItemStack` has no value `equals`, so `stream().distinct()` on stacks does nothing useful. Remove duplicates by a canonical resource key. Duplicate alternatives or output keys can make plan construction throw and stop the whole catalog.
- Merge equal outputs first. Reject a recipe with a fluid output you do not model, or more inputs than the layout can hold.
- Do not use a reloadable config rate to decide whether a recipe is supported. If the rate becomes zero or negative after a reload, return no usable variant; an exception there reaches the menu or the server tick.

Static tests can cover indexing, cache release, and layout. The rendered GUI still needs a visual check. For slow tag ingredients see [recipe index performance](../../domains/minecraft-modding/recipe-index-performance.md).