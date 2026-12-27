---
title: "Sync macOS Focus to Discord Do Not Disturb with the Social SDK"
scope: tools/discord
status: active
updated: 2026-12-28
tags: [macOS, Focus, Discord, Shortcuts, Social SDK, launchd, WatchPaths, WidgetRenderer_Activities]
---

# Sync macOS Focus to Discord Do Not Disturb with the Social SDK

- Discord's public local RPC only changes Rich Presence activity. To change the account status, use the Social SDK `SetOnlineStatus()` with OAuth2 PKCE and the presence scope, and keep the refresh credential in the login Keychain. [Social SDK API](https://discord.com/developers/docs/social-sdk/classdiscordpp_1_1Client.html) · [Local RPC surface](https://github.com/discord/discord-api-docs/blob/main/developers/topics/rpc.mdx)
- Restore the earlier status only while your own record of having set DND still holds. A one-shot helper cannot see a manual change that leaves DND and comes back between runs.

- Why the account status: Focus blocks banners, but Discord can still play its own message sound.
- Developer Portal: a name containing "Discord" was refused. Enable Public Client, add the redirect `http://127.0.0.1/callback`, then submit the Social SDK form; an individual, non-game tool got access.
- DND stays set after the helper disconnects and exits, so an on-demand helper works. One change took 4 to 18 seconds including reconnecting. Exiting between changes is also the only thing that lowered memory use.
- The macOS framework is about 70 MiB, but the same ZIP has a standalone release dylib; its arm64 slice passed signature checks and brought the install to about 12 MiB. Discord does not document thinned binaries.

## Read Focus without polling

- A LaunchAgent with `WatchPaths` on the DoNotDisturb `Assertions.json` and its parent directory gets the event even when reading the file gives `Operation not permitted`. Let it run a Shortcut that reads the current Focus; the Shortcut needs no Full Disk Access.
- Do not run the Shortcut on a timer. Every five seconds it posted Live Activities and drove `WidgetRenderer_Activities` into high CPU, swap and memory growth. Restarting that process only helps for a while; removing the polling fixes it.
## Check

- Sample by hand: `shortcuts run '<shortcut>' --output-path <new-file> --output-type public.plain-text`. Stdout may be empty on success.
- If the heat returns, look for Shortcut entries in `~/Library/Group Containers/group.com.apple.liveactivitiesd/liveactivitiesd.sql`; `Activities.request` holds base64 attributes with the Shortcut title.
- Not tested: reboot, logout/login, actual notification sound.

私人細節：用 qmd.sh --private 搜尋「Discord Focus Sync」
