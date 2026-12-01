namespace TrueShotXP.Core
{
    public sealed class XpScalingSettings
    {
        public bool ModEnabled { get; set; } = true;
        public bool IncludeCrossbows { get; set; } = false;

        // Baseline & ceiling
        public float BasePointBlankMultiplier { get; set; } = 1.0f;
        public float MaxTotalMultiplier { get; set; } = 4.0f;

        // 1. Distance scaling (meters from launch point to hit point)
        public bool Use3DDistance { get; set; } = true;
        public float DistanceMinMeters { get; set; } = 8.0f;
        public float DistanceMaxMeters { get; set; } = 60.0f;
        public float DistanceMaxBonus { get; set; } = 1.5f;

        // 2. Shooter movement scaling (horizontal XZ m/s; forced to 0 on ships)
        public float ShooterMinSpeed { get; set; } = 1.5f;
        public float ShooterMaxSpeed { get; set; } = 8.0f;
        public float ShooterMoveMaxBonus { get; set; } = 0.75f;

        // 3. Target movement scaling (m/s; uses horizontal XZ relative to ship when shooter is on a boat)
        public float TargetMinSpeed { get; set; } = 1.5f;
        public float TargetMaxSpeed { get; set; } = 8.0f;
        public float TargetMoveMaxBonus { get; set; } = 0.75f;

        // 4. Recoverable-arrow Archery Target dampener (0 = vanilla bullseye only, 1 = full unscaled bonuses)
        public float ArcheryTargetBonusScale { get; set; } = 0.40f;
    }
}
