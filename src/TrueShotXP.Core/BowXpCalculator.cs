using System;

namespace TrueShotXP.Core
{
    public static class BowXpCalculator
    {
        public static XpBreakdown Evaluate(in ShotTelemetry shot, XpScalingSettings cfg)
        {
            if (cfg == null)
                throw new ArgumentNullException(nameof(cfg));

            if (!cfg.ModEnabled)
            {
                return new XpBreakdown(0f, 0f, 0f, 0f, 0f, 0f, 1.0f);
            }

            // 1. Distance
            float distance = cfg.Use3DDistance
                ? Vec3.Distance3D(shot.LaunchPosition, shot.HitPosition)
                : Vec3.DistanceXZ(shot.LaunchPosition, shot.HitPosition);

            float distanceBonus = Ramp(
                distance,
                cfg.DistanceMinMeters,
                cfg.DistanceMaxMeters,
                Math.Max(0f, cfg.DistanceMaxBonus));

            // 2. Shooter Movement (standing on a moving ship grants 0 shooter-move XP;
            // XZ horizontal speed prevents bunny-hop XP farming in place)
            float effectiveShooterSpeed = shot.IsShooterOnShip
                ? 0f
                : shot.ShooterVelocity.MagnitudeXZ();

            float shooterMoveBonus = Ramp(
                effectiveShooterSpeed,
                cfg.ShooterMinSpeed,
                cfg.ShooterMaxSpeed,
                Math.Max(0f, cfg.ShooterMoveMaxBonus));

            // 3. Target Movement
            // - ArcheryTarget has 0 speed
            // - When shooter is on a ship, use horizontal XZ speed relative to the ship (ignores Y wave bobbing
            //   and cancels out steady tail-chase speed)
            // - On land/mount: use full 3D speed so diving flyers (Drakes/Gjalls/Deathsquitos) count
            float effectiveTargetSpeed;
            if (shot.TargetKind == TargetKind.ArcheryTarget)
            {
                effectiveTargetSpeed = 0f;
            }
            else if (shot.IsShooterOnShip)
            {
                effectiveTargetSpeed = Vec3.DistanceXZ(shot.TargetVelocity, shot.ShipVelocity);
            }
            else
            {
                effectiveTargetSpeed = shot.TargetVelocity.Magnitude3D();
            }

            float targetMoveBonus = Ramp(
                effectiveTargetSpeed,
                cfg.TargetMinSpeed,
                cfg.TargetMaxSpeed,
                Math.Max(0f, cfg.TargetMoveMaxBonus));

            // 4. Combine & apply Archery Target recoverable-arrow dampener
            float combinedBonus = distanceBonus + shooterMoveBonus + targetMoveBonus;
            if (shot.TargetKind == TargetKind.ArcheryTarget)
            {
                float targetScale = Math.Max(0f, cfg.ArcheryTargetBonusScale);
                combinedBonus *= targetScale;
            }

            float baseMult = Math.Max(0f, cfg.BasePointBlankMultiplier);
            float maxMult = Math.Max(baseMult, cfg.MaxTotalMultiplier);
            float finalMultiplier = Clamp(baseMult + combinedBonus, 0f, maxMult);

            return new XpBreakdown(
                distance,
                effectiveShooterSpeed,
                effectiveTargetSpeed,
                distanceBonus,
                shooterMoveBonus,
                targetMoveBonus,
                finalMultiplier);
        }

        private static float Ramp(float value, float minThreshold, float maxThreshold, float maxBonus)
        {
            if (maxBonus <= 0f || value <= minThreshold)
                return 0f;

            if (maxThreshold <= minThreshold)
                return maxBonus;

            float t = Clamp((value - minThreshold) / (maxThreshold - minThreshold), 0f, 1f);
            return t * maxBonus;
        }

        private static float Clamp(float val, float min, float max)
        {
            if (val < min) return min;
            if (val > max) return max;
            return val;
        }
    }
}
