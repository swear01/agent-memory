"""Rebuild the card tables per party size from Spire Codex's public run export. Streams the dump, keeps no raw runs.

usage: python update_data.py v0.115.0 OUTPUT_DIR
"""
import collections, hashlib, json, multiprocessing as mp, sys, time, urllib.request, zlib
from pathlib import Path

SITE = "https://spire-codex.com"
SIZES = (1, 2, 3, 4)
ROLES = {"IRONCLAD", "SILENT", "DEFECT", "FOOL", "REGENT", "NECROBINDER"}


def get(path):
    return urllib.request.urlopen(urllib.request.Request(SITE + path, headers={"User-Agent": "sts2-card-tables"}), timeout=60)


def reduce_run(run, version):
    """One entry per seat, or None when the run is outside the sample."""
    n = len(run["players"])
    if (run["build_id"] != version or run["ascension"] != 10 or run["game_mode"] != "standard"
            or run.get("is_custom_game") or run.get("modifiers") or n not in SIZES):
        return None
    seats = {p["id"]: p for p in run["players"]}
    out = []
    for pid, player in seats.items():
        role = player["character"].split(".")[-1]
        if role not in ROLES:
            continue
        floors, number = [], 0
        for act, points in enumerate(run["map_point_history"], 1):
            for point in points:
                number += 1
                if any(r.get("room_type") == "shop" for r in point["rooms"]):
                    continue  # Shop shelves are not card rewards.
                for stats in point["player_stats"]:
                    if stats["player_id"] == pid and stats.get("card_choices"):
                        floors.append((act, number, [(c["card"]["id"].split(".")[-1], bool(c["was_picked"])) for c in stats["card_choices"]]))
        deck = {c["id"].split(".")[-1] for c in player["deck"]}
        out.append((role, floors, deck))
    return (run["seed"], run["start_time"]), n, bool(run["win"]), out


def work(args):
    lines, version = args
    kept, bad = [], 0
    for line in lines:
        try:
            item = reduce_run(json.loads(line), version)
            if item:
                kept.append(item)
        except (KeyError, TypeError, ValueError, AttributeError):
            bad += 1
    return kept, len(lines), bad


def batches(path, version, digest):
    unzip, tail, lines = zlib.decompressobj(31), b"", []
    with get(path) as response:
        while chunk := response.read(1 << 20):
            digest.update(chunk)
            while chunk:
                *full, tail = (tail + unzip.decompress(chunk)).split(b"\n")
                lines += full
                chunk = unzip.unused_data
                if chunk:
                    unzip = zlib.decompressobj(31)
            if len(lines) >= 400:
                yield lines, version
                lines = []
    if tail:
        lines.append(tail)
    yield [x for x in lines if x], version


def main(version, output):
    started = time.time()
    entry = json.load(get("/api/exports/runs/manifest"))["versions"][version]
    digest, seen, total, bad = hashlib.sha256(), set(), 0, 0
    tables = {n: {r: {"games": 0, "wins": 0, "floors": collections.defaultdict(lambda: [0, collections.defaultdict(lambda: [0, 0])]),
                      "deck": collections.defaultdict(lambda: [0, 0])} for r in ROLES} for n in SIZES}
    with mp.Pool(4) as pool:
        for kept, count, failed in pool.imap(work, batches(entry["url"], version, digest), chunksize=1):
            total += count
            bad += failed
            for key, n, win, seats in kept:
                if key in seen:  # Every player of a co-op run may upload it.
                    continue
                seen.add(key)
                for role, floors, deck in seats:
                    t = tables[n][role]
                    t["games"] += 1
                    t["wins"] += win
                    for card in deck:
                        t["deck"][card][0] += 1
                        t["deck"][card][1] += win
                    for act, floor, choices in floors:
                        f = t["floors"][act, floor]
                        f[0] += max(1, round(len(choices) / 3))
                        for card, picked in choices:
                            f[1][card][0] += 1
                            f[1][card][1] += picked
    if digest.hexdigest() != entry["sha256"]:
        raise SystemExit("Download is incomplete, nothing was written")
    if bad > total * .01:
        raise SystemExit(f"{bad} of {total} runs could not be read, nothing was written")
    Path(output).mkdir(parents=True, exist_ok=True)
    for n, roles in tables.items():
        data = {"game_version": version, "players": n, "through": entry["data_through"][:10], "characters": [
            {"id": r, "games": t["games"], "wins": t["wins"],
             "floors": [{"act": a, "floor": f, "rewards": v[0], "cards": [{"id": c, "offered": o, "picked": p} for c, (o, p) in sorted(v[1].items())]}
                        for (a, f), v in sorted(t["floors"].items())],
             "decks": {c: v for c, v in sorted(t["deck"].items())}} for r, t in sorted(roles.items())]}
        # Not .json: the game probes every .json below mods/ as a manifest.
        Path(output, f"coop-{n}p.dat").write_text(json.dumps(data, separators=(",", ":")), encoding="utf-8")
        print(f"{n}P", {r: (t["games"], round(100 * t["wins"] / max(1, t["games"]), 1)) for r, t in sorted(roles.items())})
    print(f"{total} uploads, {bad} unreadable, {len(seen)} distinct runs kept, {time.time() - started:.0f}s")


if __name__ == "__main__":
    main(*sys.argv[1:])
