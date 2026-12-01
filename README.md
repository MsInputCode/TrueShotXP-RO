# TrueShotXP

I made an amazing shot on a running deer from a distance, and I thought to myself, "it sucks that my best bow shot ever counts the same as if I shot it while it was standing still right in front of me..." So this makes Valheim's **Bows** skill XP reward shot difficulty instead of point-blank spam. Harder shots—longer range, moving targets, and kiting or mounted archery—award higher XP, with server-enforced configuration sync.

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
