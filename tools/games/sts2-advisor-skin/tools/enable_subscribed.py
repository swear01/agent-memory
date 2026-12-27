"""Wait for a Workshop item to download, then enable it in the game's settings while the game is closed.

usage: python enable_subscribed.py ITEM_FOLDER SETTINGS_FILE
"""
import glob, json, os, shutil, subprocess, sys, time

folder, path = sys.argv[1:]


def running():
    return b"SlayTheSpire2" in subprocess.run(["tasklist", "/FI", "IMAGENAME eq SlayTheSpire2.exe"], capture_output=True).stdout


def manifests():
    for f in glob.glob(folder + "/**/*.json", recursive=True):
        try:
            d = json.load(open(f, encoding="utf-8-sig"))
        except ValueError:
            continue
        if isinstance(d, dict) and "id" in d and "version" in d:
            yield d


deadline = time.time() + 3 * 3600
while not list(manifests()):
    if time.time() > deadline:
        sys.exit("not subscribed within 3 hours")
    time.sleep(3)
time.sleep(5)  # Let the download finish.
while True:
    while running():
        time.sleep(2)
    time.sleep(6)
    if not running():
        break

text = open(path, "rb").read().decode("utf-8")
data = json.loads(text)
mods = data["mod_settings"]["mod_list"]
for d in manifests():
    entry = next((m for m in mods if m["id"] == d["id"]), None)
    if entry is None:
        entry = {"id": d["id"]}
        mods.append(entry)
    entry.update(is_enabled=True, source="steam_workshop")
    print("enabled", d["id"], d["version"], "min game", d.get("min_game_version"), "deps", d.get("dependencies"), "affects_gameplay", d.get("affects_gameplay"))
line = "\r\n" if "\r\n" in text else "\n"
shutil.copy2(path, path + ".before-whocarried")
with open(path + ".new", "w", encoding="utf-8", newline="") as f:
    f.write(json.dumps(data, ensure_ascii=False, indent=2).replace("\n", line) + (line if text.endswith("\n") else ""))
os.replace(path + ".new", path)
