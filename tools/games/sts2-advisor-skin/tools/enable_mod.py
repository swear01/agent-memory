"""Enable the advisor and its skin in the game's settings, once the game has closed.

usage: python enable_mod.py SETTINGS_FILE [--now]
"""
import json, os, shutil, subprocess, sys, time

path, now = sys.argv[1], "--now" in sys.argv


def running():
    out = subprocess.run(["tasklist", "/FI", "IMAGENAME eq SlayTheSpire2.exe"], capture_output=True).stdout
    return b"SlayTheSpire2" in out


while not now:
    while running():
        time.sleep(2)
    time.sleep(6)  # Let the last save and Steam's sync finish.
    if not running():
        break

raw = open(path, "rb").read()
text = raw.decode("utf-8")
data = json.loads(text)
mods = data["mod_settings"]["mod_list"]
data["mod_settings"]["mods_enabled"] = True
base = next(m for m in mods if m["id"] == "AlphaDefectAdvisor")
base["is_enabled"] = True
skin = next((m for m in mods if m["id"] == "AdvisorSkin"), None)
if skin is None:
    skin = {"id": "AdvisorSkin", "is_enabled": True, "source": "mods_directory"}
    mods.insert(mods.index(base) + 1, skin)
skin["is_enabled"] = True
line = "\r\n" if "\r\n" in text else "\n"
result = json.dumps(data, ensure_ascii=False, indent=2).replace("\n", line) + (line if text.endswith("\n") else "")
if result != text:
    shutil.copy2(path, path + ".before-advisorskin")
    with open(path + ".new", "w", encoding="utf-8", newline="") as f:
        f.write(result)
    os.replace(path + ".new", path)
print("saved", [m for m in json.load(open(path, encoding="utf-8"))["mod_settings"]["mod_list"] if "Advisor" in m["id"]])
