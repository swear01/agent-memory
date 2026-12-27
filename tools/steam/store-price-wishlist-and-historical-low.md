---
title: Look up Steam wishlist, owned games, real prices and historical lows
scope: tools/steam
status: active
updated: 2026-12-28
---

Use when recommending or checking Steam games to buy: wishlist, owned games, regional price, historical low. Checked 2026-12.

## Data sources

- **Wishlist (public profile, no key):** `https://api.steampowered.com/IWishlistService/GetWishlist/v1/?steamid=<SteamID64>` returns app IDs only.
- **Owned, wishlist, ignored, cart:** in a browser signed in to the store, fetch `/dynamicstore/userdata/?t=<timestamp>`: `rgOwnedApps` (includes DLC), `rgWishlist`, `rgIgnoredApps`, `rgAppsInCart`, `rgPackagesInCart`. The timestamp avoids a cached copy.
- **What was just bought:** `/account/licenses/` lists items by date. A game bought through a bundle appears under its own name.
- **Real price (no key):** `https://api.steampowered.com/IStoreBrowseService/GetItems/v1/?input_json=<urlencoded JSON>` with `ids:[{appid}]`, `context:{language,country_code}` and `data_request:{include_reviews,include_release,include_platforms,include_supported_languages,include_tag_count,include_basic_info}`. Batches of 50 work. `elanguage` 6 and 7 are Simplified and Traditional Chinese.
- **Finding candidates:** `/search/results/?query&infinite=1&count=100&start=<n>&specials=1&category1=998&cc=<CC>&maxprice=<n>&tags=<id>,<id>&untags=<id>&supportedlang=<lang>&sort_by=Reviews_DESC` returns JSON with `results_html`. Tag IDs are in `/tagdata/populartags/english`. Run 4 to 6 requests at a time; larger bursts fail.
- **Historical low:** open `https://isthereanydeal.com/game/<slug>/info/` in a real browser and wait about 2 seconds; plain HTML has no prices. `H` means at the all-time low, `S` the store low. The page shows the date and shop, so check whether the low was on another store.

## Traps

- **Search result prices can be lower than the standalone price.** They may include a bundle discount. Take the price from GetItems, and the cart total from `/cart/`.
- **A bundle's headline discount is mostly the games' own sales.** Compare the bundle with the sum of standalone prices, then with the sum of the historical lows. "Complete the set" bundles subtract games already owned, so a one-game remainder can be cheaper than buying it alone.
- **Search rows with few reviews can show no usable count.** A parser that takes the largest number then returns the percentage. If the count equals the percentage, get `review_count` from GetItems.
- **A game missing the `Desktop Companion` tag can still be a desktop overlay.** Read the description too.
- An all-time low on a game released weeks ago says little, because it has almost no price history. Weigh release date and how often the same low has come back.
- SteamDB blocks automated access and forbids scraping; use the sources above. CheapShark works without a key but only in USD.
