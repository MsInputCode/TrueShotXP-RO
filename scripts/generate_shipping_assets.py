import json
import math
import re
import struct
import zlib
from pathlib import Path

plugin_cs = Path("src/TrueShotXP/TrueShotXPPlugin.cs").read_text()
m = re.search(r'PluginVersion\s*=\s*"([^"]+)"', plugin_cs)
version = m.group(1) if m else "0.1.0"

def write_rgba_png(path: Path, w: int, h: int, pixels):
    raw = bytearray()
    for y in range(h):
        raw.append(0)
        row = pixels[y * w:(y + 1) * w]
        for r, g, b, a in row:
            raw.extend((r, g, b, a))

    def chunk(tag: bytes, data: bytes) -> bytes:
        crc = zlib.crc32(tag + data) & 0xFFFFFFFF
        return struct.pack(">I", len(data)) + tag + data + struct.pack(">I", crc)

    ihdr = struct.pack(">IIBBBBB", w, h, 8, 6, 0, 0, 0)
    idat = zlib.compress(bytes(raw), 9)
    path.write_bytes(b"\x89PNG\r\n\x1a\n" + chunk(b"IHDR", ihdr) + chunk(b"IDAT", idat) + chunk(b"IEND", b""))

def build_archery_icon(size=256):
    px = [(0, 0, 0, 0)] * (size * size)
    cx, cy = 128.0, 132.0
    ax0, ay0 = 128.0, 132.0
    ax1, ay1 = 220.0, 36.0
    adx, ady = ax1 - ax0, ay1 - ay0
    alen2 = adx * adx + ady * ady

    for y in range(size):
        for x in range(size):
            dx, dy = x - cx, y - cy
            r = math.hypot(dx, dy)

            if r > 118.0:
                alpha = int(max(0.0, min(1.0, (121.0 - r) / 3.0)) * 255)
                if alpha > 0:
                    px[y * size + x] = (20, 18, 16, alpha)
                continue

            if r >= 106.0:
                bevel = 0.85 + 0.15 * ((-dx - dy) / max(1.0, r * 1.414))
                cr, cg, cb = int(196 * bevel), int(146 * bevel), int(68 * bevel)
            elif r >= 82.0:
                grain = 1.0 + 0.06 * math.sin(y * 0.45)
                cr, cg, cb = int(46 * grain), int(36 * grain), int(30 * grain)
            elif r >= 56.0:
                cr, cg, cb = 44, 88, 96
            elif r >= 30.0:
                cr, cg, cb = 164, 48, 42
            else:
                glow = max(0.0, 1.0 - (r / 30.0))
                cr = min(255, int(228 + 27 * glow))
                cg = min(255, int(172 + 64 * glow))
                cb = min(255, int(48 + 70 * glow))

            for edge in (106.0, 82.0, 56.0, 30.0):
                if abs(r - edge) < 1.4:
                    cr, cg, cb = int(cr * 0.45), int(cg * 0.45), int(cb * 0.45)

            if r < 16.0:
                g = (16.0 - r) / 16.0
                cr = min(255, int(cr + (255 - cr) * g * 0.55))
                cg = min(255, int(cg + (245 - cg) * g * 0.55))
                cb = min(255, int(cb + (190 - cb) * g * 0.55))

            t = ((x - ax0) * adx + (y - ay0) * ady) / alen2
            proj_x = ax0 + max(0.0, min(1.0, t)) * adx
            proj_y = ay0 + max(0.0, min(1.0, t)) * ady
            perp = math.hypot(x - proj_x, y - proj_y)

            if 0.74 <= t <= 0.98 and 2.5 < perp <= 12.5:
                stripe = math.sin((t - 0.74) * 95.0 - perp * 0.45)
                cr = 225 if stripe > -0.3 else 185
                cg = 232 if stripe > -0.3 else 195
                cb = 238 if stripe > -0.3 else 205

            if -0.05 <= t <= 0.14:
                tip_w = max(0.0, (t + 0.05) / 0.19) * 8.5
                if perp <= tip_w:
                    cr, cg, cb = 222, 230, 240

            if 0.04 <= t <= 1.02 and perp <= 3.1:
                cr, cg, cb = (214, 168, 102) if perp <= 1.8 else (92, 64, 34)

            px[y * size + x] = (cr, cg, cb, 255)

    return px

write_rgba_png(Path("packaging/icon.png"), 256, 256, build_archery_icon())

Path("LICENSE").write_text("""Creative Commons Attribution-NonCommercial-ShareAlike 4.0 International (CC BY-NC-SA 4.0)

Copyright (c) 2026 MsInputMods

This license applies to all source code, compiled plugin binaries (.dll), icons, and documentation in this repository/package.

You are free to:
- Share: copy and redistribute the material in any medium or format.
- Adapt: remix, transform, and build upon the material.

Under the following terms:
- Attribution: You must give appropriate credit to MsInputMods, provide a link to the license, and indicate if changes were made.
- NonCommercial: You may NOT use this material for commercial purposes, paid modpacks, paywalled servers, or any form of monetization.
- ShareAlike: If you remix, transform, or build upon the material, you must distribute your contributions under the same license (CC BY-NC-SA 4.0).

Full legal code: https://creativecommons.org/licenses/by-nc-sa/4.0/legalcode
""")

Path("README.md").write_text("""# TrueShotXP

Makes Valheim's **Bows** skill XP reward shot difficulty instead of point-blank spam. Harder shots—longer range, moving targets, and kiting or mounted archery—award higher XP, with server-enforced configuration sync.

## What Changes

- **Shot Distance Counts:** Shots beyond point-blank (`8m` default) scale up smoothly to a configurable max distance bonus (`+1.5x` at `60m` default).
- **Moving Targets Grant More XP:** Hitting running, strafing, or flying creatures awards up to `+0.75x` bonus XP based on speed.
- **Moving Shooter & Mounted Archery:** Shooting while moving on foot or riding a mount (`Sadle` — Lox, Asksvin, OdinHorse) awards up to `+0.75x` bonus XP, stacking with distance and target movement. Jumping vertically in place grants nothing.
- **Smart Boat & Sea Serpent Handling:** Standing on or steering a boat never gives free "moving shooter" XP, and target speed from a boat is measured horizontally relative to the ship—ignoring wave bobbing and steady tail-chases while rewarding lateral lunges and passes.
- **T.W.I.G. & Archery Target Support:**
  - **T.W.I.G.** and live creatures receive full distance and movement bonuses.
  - **Archery Targets** preserve vanilla's bullseye accuracy curve and apply a configurable dampener (`0.40x` default) to bonus XP since arrows are recoverable.
- **Broad Mod Compatibility:** Works seamlessly with vanilla bows, modded bows (including *Hunter Legacy*), and optionally Crossbows.

## Configuration & Server Sync

Powered by **ConditionalConfigSync**. All gameplay values in `BepInEx/config/MsInputMods.TrueShotXP.cfg` are **server-controlled** and sync automatically to connected clients:

| Section | Setting | Default | Description |
| :--- | :--- | :---: | :--- |
| `0. General` | `ModEnabled` | `true` | Master toggle for TrueShotXP. |
| `0. General` | `IncludeCrossbows` | `false` | Also apply scaling to `Crossbows` skill. |
| `1. Baseline & Caps` | `BasePointBlankMultiplier` | `1.0` | Baseline multiplier for stationary point-blank hits (`1.0` = vanilla). |
| `1. Baseline & Caps` | `MaxTotalMultiplier` | `4.0` | Hard ceiling when all bonuses stack. |
| `2. Distance` | `Use3DDistance` | `true` | Use 3D launch-to-hit distance (`false` = horizontal XZ only). |
| `2. Distance` | `DistanceMinMeters` / `DistanceMaxMeters` | `8.0` / `60.0` | Distance range (meters) over which distance bonus ramps up. |
| `2. Distance` | `DistanceMaxBonus` | `1.5` | Max additive bonus at `DistanceMaxMeters`. |
| `3. Shooter Movement` | `ShooterMinSpeed` / `ShooterMaxSpeed` | `1.5` / `8.0` | Horizontal foot/mount speed range (`m/s`). Forced to `0` on boats. |
| `3. Shooter Movement` | `ShooterMoveMaxBonus` | `0.75` | Max additive bonus for shooting on the move. |
| `4. Target Movement` | `TargetMinSpeed` / `TargetMaxSpeed` | `1.5` / `8.0` | Target speed range (`m/s`); relative horizontal speed when on a boat. |
| `4. Target Movement` | `TargetMoveMaxBonus` | `0.75` | Max additive bonus for hitting moving targets. |
| `5. Archery Target` | `ArcheryTargetBonusScale` | `0.40` | Dampener on distance/movement bonuses for recoverable-arrow Archery Targets. |
| `6. Diagnostics` | `EnableDebugLogs` | `false` | **Client-local:** prints shot distance, speeds, and XP math to BepInEx log. |

## Installation

1. Install **BepInExPack_Valheim** and **shudnal-ConditionalConfigSync**.
2. Install **TrueShotXP** via **Gale**, **r2modman**, or extract into `BepInEx/plugins/MsInputMods-TrueShotXP/`.
3. Required on both server and clients when playing multiplayer.

## License

Released under **CC BY-NC-SA 4.0** (free to share and adapt with attribution; commercial use and monetization prohibited).
""")

manifest = {
    "name": "TrueShotXP",
    "version_number": version,
    "website_url": "",
    "description": "Rewards harder bow shots with dynamic XP scaling for shot distance, moving targets, and kiting/mounted archery, with smart boat physics and server config sync.",
    "dependencies": [
        "denikson-BepInExPack_Valheim-5.4.2360",
        "shudnal-ConditionalConfigSync-1.0.11"
    ]
}
Path("packaging/manifest.json").write_text(json.dumps(manifest, indent=2) + "\n")

Path("packaging/CHANGELOG.md").write_text(f"""# Changelog

## {version}
- Initial release under MsInputMods.
- Added configurable shot distance, shooter/mount movement, and target movement Bow XP scaling.
- Added boat deck movement exclusion and horizontal (XZ) relative target speed on ships.
- Added dampened bonus scaling for recoverable-arrow Archery Targets and full scaling for T.W.I.G. / creatures.
- Integrated server-enforced config sync via ConditionalConfigSync.
""")

print("Generated icon.png (256x256), LICENSE, README.md, manifest.json, and CHANGELOG.md")
