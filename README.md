# planet-evo-frida

Frida ARM64 patcher for Planet Evolution: Idle Clicker (`com.leekandribsgames.planetevolution`) on LDPlayer 9.

## What it does
- Doubles your current prestige multiplier every time you press Prestige (`bi.Prestige`)
- Removes the planet/multiplier lock on Prestige so you can spam it (`PrestigePopup.OnButtonPressed`, `bm.tq`)
- Spending currency adds instead of subtracting and skips cost checks (`cu.bhm`, `cu.bhl`)
- 1024x premium currency gain (`cu.bhn`)
- Gravity upgrades are free and add the cost to your gravity (`cu.bhh`)

## Setup
Needs LDPlayer 9 with root + local ADB debugging enabled, `pip install frida-tools`, and `frida-server` (x86_64) running on port `27042`:

```powershell
C:\LDPlayer\LDPlayer9\adb.exe forward tcp:27042 tcp:27042
C:\LDPlayer\LDPlayer9\adb.exe shell "su -c '/data/local/tmp/frida-server -l 0.0.0.0:27042 &'"
```

## Run
GUI:
```powershell
pythonw mod_ui.py
```
Click **Launch & Patch (`--spawn`)** so it patches before Houdini JITs the functions.

CLI:
```powershell
python apply_mod.py --spawn
```

## Files
- `mod_ui.py` - Tkinter UI (launch/patch, attach/patch, restore bytes)
- `apply_mod.py` - CLI patcher
- `probe.py` - Checks loaded `libil2cpp.so` base address/ranges
- `csharp/` - Decompiled `Assembly-CSharp.dll` dump
