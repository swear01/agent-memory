---
title: Bitwarden CLI against the user's self-hosted server
scope: tools/bitwarden
machine: swairM5
status: active
updated: 2026-12-13
---

# Bitwarden CLI with user's self-hosted server

- Server: https://swever.tailbfa9de.ts.net (Tailscale only). Desktop app config at ~/Library/Containers/com.bitwarden.desktop/Data/Library/Application Support/Bitwarden/data.json.
- `bw` (Homebrew, /opt/homebrew/bin/bw) on SwairM5: `bw config server https://swever.tailbfa9de.ts.net` must be set before `bw login`, else it hits bitwarden.com.
- **Preferred on SwairM5 (when `vault` is set up)**: do not ask the user to run `bw login` / `bw unlock`. Run `vault list >/dev/null` so `vault` unlocks via macOS Keychain (`vault-cli`/`master`), then export `BITWARDENCLI_APPDATA_DIR="${XDG_STATE_HOME:-$HOME/.local/state}/vault/bw"` and `BW_SESSION="$(cat "${XDG_STATE_HOME:-$HOME/.local/state}/vault/session")"`. Build item JSON in Python (never echo secrets), pipe `bw --nointeraction encode | bw --nointeraction create item`, attach files with `bw --nointeraction create attachment --file … --itemid …`, run `bw --nointeraction sync`, and `touch "${XDG_STATE_HOME:-$HOME/.local/state}/vault/synced"` so `vault` immediately sees the new item. Verify attachments with `bw --nointeraction get attachment` + `shasum -a 256` and secrets with `vault run` (`cmp -s`, never print). Do not `bw lock` or delete `vault`'s state files.
- **Fallback without `vault`**: user runs `bw login` and `bw unlock --raw > ~/.bw_session && chmod 600 ~/.bw_session` (master password; unlock before login leaves the file empty), then agent uses `BW_SESSION=$(cat ~/.bw_session)`, creates/verifies as above, and finishes with `bw lock && rm -P ~/.bw_session`.
- zsh: unmatched glob in `ls ~/x-*` aborts the command under `set -e`; use `ls … 2>&1 || true`.
