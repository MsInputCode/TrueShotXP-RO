using System;

namespace TrueShotXP.Core
{
    public enum TargetKind
    {
        CreatureOrDummy = 0, // Live creatures and T.W.I.G. (Character entities)
        ArcheryTarget = 1    // Constructible Archery Target piece (recoverable arrows)
    }

    public readonly struct Vec3
    {
        public readonly float X;
        public readonly float Y;
        public readonly float Z;

        public Vec3(float x, float y, float z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        public float Magnitude3D() =>
            (float)Math.Sqrt((X * X) + (Y * Y) + (Z * Z));

        public float MagnitudeXZ() =>
            (float)Math.Sqrt((X * X) + (Z * Z));

        public static float Distance3D(Vec3 a, Vec3 b) =>
            new Vec3(a.X - b.X, a.Y - b.Y, a.Z - b.Z).Magnitude3D();

        public static float DistanceXZ(Vec3 a, Vec3 b) =>
            new Vec3(a.X - b.X, 0f, a.Z - b.Z).MagnitudeXZ();
    }

    public readonly struct ShotTelemetry
    {
        public Vec3 LaunchPosition { get; }
        public Vec3 HitPosition { get; }
        public Vec3 ShooterVelocity { get; } // Player foot velocity OR Mount (Sadle) velocity
        public Vec3 ShipVelocity { get; }    // Non-zero when IsShooterOnShip is true
        public Vec3 TargetVelocity { get; }  // Zero for T.W.I.G. and ArcheryTarget
        public bool IsShooterOnShip { get; }
        public TargetKind TargetKind { get; }

        public ShotTelemetry(
            Vec3 launchPosition,
            Vec3 hitPosition,
            Vec3 shooterVelocity,
            Vec3 shipVelocity,
            Vec3 targetVelocity,
            bool isShooterOnShip,
            TargetKind targetKind)
        {
            LaunchPosition = launchPosition;
            HitPosition = hitPosition;
            ShooterVelocity = shooterVelocity;
            ShipVelocity = shipVelocity;
            TargetVelocity = targetVelocity;
            IsShooterOnShip = isShooterOnShip;
            TargetKind = targetKind;
        }
    }

    public readonly struct XpBreakdown
    {
        public float ShotDistance { get; }
        public float EffectiveShooterSpeed { get; }
        public float EffectiveTargetSpeed { get; }
        public float DistanceBonus { get; }
        public float ShooterMoveBonus { get; }
        public float TargetMoveBonus { get; }
        public float FinalMultiplier { get; }

        public XpBreakdown(
            float shotDistance,
            float effectiveShooterSpeed,
            float effectiveTargetSpeed,
            float distanceBonus,
            float shooterMoveBonus,
            float targetMoveBonus,
            float finalMultiplier)
        {
            ShotDistance = shotDistance;
            EffectiveShooterSpeed = effectiveShooterSpeed;
            EffectiveTargetSpeed = effectiveTargetSpeed;
            DistanceBonus = distanceBonus;
            ShooterMoveBonus = shooterMoveBonus;
            TargetMoveBonus = targetMoveBonus;
            FinalMultiplier = finalMultiplier;
        }
    }
}
