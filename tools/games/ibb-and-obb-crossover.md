---
title: ibb & obb on Apple Silicon through CrossOver - fixes, testing, checkpoint jump
scope: tools/games
status: active
updated: 2026-12-28
---

# ibb & obb (Steam 95400) on an Apple Silicon Mac

The Mac build is 32-bit only, so run the Windows build in CrossOver with the `opengl32.dll` proxy from
[swear01/game-patch](https://github.com/swear01/game-patch/tree/main/Ibb-and-Obb). It fixes the black screen with sound,
the crackling music and most stutter. Build and install steps are in its README. After a launch, `ibbfix.log` in the game
folder must show `fmod: attach, 5`, `math: 31` and `shader cache: 1`.

- Causes, dead ends and how to apply the method to another old game: [old OpenGL games in CrossOver](old-opengl-windows-game-black-screen-crossover.md).
- The game ignores a normal `kill`; back up `Player.sav`, then `kill -9`. The save holds finished levels only, not the position in a level.
- Replacing the DLL while the game runs is safe (`install.sh` renames it into place); it takes effect at the next launch.
- Do not cache compiled Cg shaders by loading them back as `CG_OBJECT`: textures and backgrounds come out wrong even when the program text is equal. Reuse only programs that were never loaded.
- Judge a rendering change by screenshots first, then by frame times. Frame times of a fully covered window are meaningless.

## Dock icon stays after the game is closed

`lsappinfo list` shows `ibb & obb` as `exited-with-subordinates`: macOS keeps the CrossOver launcher's icon while the bottle's
Steam runs. Close the game, then run `wine --bottle Steam 'C:\Program Files (x86)\Steam\steam.exe' -shutdown`. A `winedevice.exe`
left with no `wineserver` running is an orphan that needs `kill -9`.

## Online session drops for a moment

Read `Steam/logs/connection_log.txt` in the bottle. `OnNetworkDeviceStateChange -- Lost device` followed by
`FailDueToNoHearbeatResponse` and a new `local address` means that the Mac changed Wi-Fi network (for example to a phone
hotspot), not a game fault. Turn off auto-join for the other network.

## Separate test copy

Clone the game folder inside the bottle (`cp -Rc`) and change `constants/constants.txt` there only. The game then disables
saving, achievements and online play by itself.

- Set `DISABLE_ALL_DEBUG_STUFF false`, `NO_STEAM_BUILD true`, `GO_STRAIGHT_TO_GAME true`. The Steam check runs before the file is read, so also set byte `base+0x587a04` to 1 from the test DLL's constructor. Without it the copy starts the real game through Steam.
- `NO_STEAM_BUILD false` with that byte set, or `GO_STRAIGHT_TO_GAME false`, crashes at start with `Ibb and obb crashed! :(`.
- One Enter passes the first prompt; a second one opens the pause menu, where nothing moves in local play.
- Before sending keys, check that the window belongs to the copy: both games use class `SCEFrameworkClass`.

## Jump both players to a later checkpoint

Verified in an online session, from the host. It writes memory only, and the file check does not look at memory. Get the
players' agreement; crystals on the way are not collected and the short finishing time may reach the leaderboard.

1. Run a 32-bit Windows helper in the same bottle with `ReadProcessMemory`/`WriteProcessMemory` (image base 0x400000).
2. State map head: `[0x987264]`; find key 3 (key at node+0xc, value at node+0x10) = level context. Respawn manager: `[ctx+0x98]`. Level: `[ctx+0x1c]`.
3. Checkpoints: map head `[level+0xc0]`, key = player 0 or 1, pointers to x,y floats from `[node+0x1c]` to `[node+0x20]`.
4. Write float `mgr+0x24` = checkpoint x + 1, float `mgr+0x20` = 0, int `mgr+4` = 4. Both players respawn there and `mgr+4` returns to 1.
5. Later checkpoints exist only once their part is loaded. If none is ahead, briefly move the last checkpoint 250-500 further, respawn, restore it, and use the new ones. Wait 3 s between jumps.

Positions from the `chunks/*.tmx` files: sum the chunk widths and add object x / 8. A level entered from the menu has the 450 wide
Limbo in front, so add about 450. In 4-3 the checkpoint before the three chasing monsters is at x 4192.
