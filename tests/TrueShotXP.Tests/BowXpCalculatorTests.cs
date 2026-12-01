using TrueShotXP.Core;
using Xunit;

namespace TrueShotXP.Tests
{
    public class BowXpCalculatorTests
    {
        private static XpScalingSettings DefaultConfig() => new XpScalingSettings();

        [Fact]
        public void PointBlank_StationaryCreatureOrTwig_ReturnsVanillaBaseline()
        {
            var cfg = DefaultConfig();
            var shot = new ShotTelemetry(
                launchPosition: new Vec3(0, 0, 0),
                hitPosition: new Vec3(0, 0, 4f),
                shooterVelocity: new Vec3(0, 0, 0),
                shipVelocity: new Vec3(0, 0, 0),
                targetVelocity: new Vec3(0, 0, 0),
                isShooterOnShip: false,
                targetKind: TargetKind.CreatureOrDummy);

            var result = BowXpCalculator.Evaluate(shot, cfg);

            Assert.Equal(1.0f, result.FinalMultiplier, 4);
            Assert.Equal(0f, result.DistanceBonus, 4);
            Assert.Equal(0f, result.ShooterMoveBonus, 4);
            Assert.Equal(0f, result.TargetMoveBonus, 4);
        }

        [Fact]
        public void MaxDistance_StationaryTarget_AwardsFullDistanceBonus()
        {
            var cfg = DefaultConfig();
            var shot = new ShotTelemetry(
                launchPosition: new Vec3(0, 0, 0),
                hitPosition: new Vec3(0, 0, 60f),
                shooterVelocity: new Vec3(0, 0, 0),
                shipVelocity: new Vec3(0, 0, 0),
                targetVelocity: new Vec3(0, 0, 0),
                isShooterOnShip: false,
                targetKind: TargetKind.CreatureOrDummy);

            var result = BowXpCalculator.Evaluate(shot, cfg);

            Assert.Equal(1.5f, result.DistanceBonus, 4);
            Assert.Equal(2.5f, result.FinalMultiplier, 4);
        }

        [Fact]
        public void ShooterAndTargetBothMoving_StacksBonusesAdditively()
        {
            var cfg = DefaultConfig();
            var shot = new ShotTelemetry(
                launchPosition: new Vec3(0, 0, 0),
                hitPosition: new Vec3(0, 0, 34f),
                shooterVelocity: new Vec3(8f, 0, 0),
                shipVelocity: new Vec3(0, 0, 0),
                targetVelocity: new Vec3(-8f, 0, 0),
                isShooterOnShip: false,
                targetKind: TargetKind.CreatureOrDummy);

            var result = BowXpCalculator.Evaluate(shot, cfg);

            Assert.Equal(0.75f, result.DistanceBonus, 3);
            Assert.Equal(0.75f, result.ShooterMoveBonus, 3);
            Assert.Equal(0.75f, result.TargetMoveBonus, 3);
            Assert.Equal(3.25f, result.FinalMultiplier, 3);
        }

        [Fact]
        public void BunnyHoppingInPlace_GrantsZeroShooterMovementBonus()
        {
            var cfg = DefaultConfig();
            var shot = new ShotTelemetry(
                launchPosition: new Vec3(0, 0, 0),
                hitPosition: new Vec3(0, 0, 3f),
                shooterVelocity: new Vec3(0, 6f, 0),
                shipVelocity: new Vec3(0, 0, 0),
                targetVelocity: new Vec3(0, 0, 0),
                isShooterOnShip: false,
                targetKind: TargetKind.CreatureOrDummy);

            var result = BowXpCalculator.Evaluate(shot, cfg);

            Assert.Equal(0f, result.ShooterMoveBonus, 4);
            Assert.Equal(1.0f, result.FinalMultiplier, 4);
        }

        [Fact]
        public void BoatAndSeaSerpent_MatchingTailChaseWithWaveBobbing_GrantsZeroMovementBonus()
        {
            var cfg = DefaultConfig();
            var shot = new ShotTelemetry(
                launchPosition: new Vec3(0, 2f, 0),
                hitPosition: new Vec3(0, 0f, -20f),
                shooterVelocity: new Vec3(0, 3f, 7f),
                shipVelocity: new Vec3(0, 3f, 7f),
                targetVelocity: new Vec3(0, -2f, 7f),
                isShooterOnShip: true,
                targetKind: TargetKind.CreatureOrDummy);

            var result = BowXpCalculator.Evaluate(shot, cfg);

            Assert.Equal(0f, result.ShooterMoveBonus, 4);
            Assert.Equal(0f, result.TargetMoveBonus, 4);
            Assert.True(result.DistanceBonus > 0f);
        }

        [Fact]
        public void BoatAndSeaSerpent_LateralPassOrOppositeLunge_GrantsRelativeTargetBonusOnly()
        {
            var cfg = DefaultConfig();
            var shot = new ShotTelemetry(
                launchPosition: new Vec3(0, 0, 0),
                hitPosition: new Vec3(15f, 0, 0),
                shooterVelocity: new Vec3(0, 0, 6f),
                shipVelocity: new Vec3(0, 0, 6f),
                targetVelocity: new Vec3(6f, 0, 0),
                isShooterOnShip: true,
                targetKind: TargetKind.CreatureOrDummy);

            var result = BowXpCalculator.Evaluate(shot, cfg);

            Assert.Equal(0f, result.ShooterMoveBonus, 4);
            Assert.Equal(0.75f, result.TargetMoveBonus, 4);
        }

        [Fact]
        public void ArcheryTarget_LongRangeMovingShot_AppliesDampenedBonus()
        {
            var cfg = DefaultConfig();
            var shot = new ShotTelemetry(
                launchPosition: new Vec3(0, 0, 0),
                hitPosition: new Vec3(0, 0, 60f),
                shooterVelocity: new Vec3(8f, 0, 0),
                shipVelocity: new Vec3(0, 0, 0),
                targetVelocity: new Vec3(0, 0, 0),
                isShooterOnShip: false,
                targetKind: TargetKind.ArcheryTarget);

            var result = BowXpCalculator.Evaluate(shot, cfg);

            Assert.Equal(1.90f, result.FinalMultiplier, 4);
        }

        [Fact]
        public void MaxTotalMultiplier_ClampsExtremeValues()
        {
            var cfg = DefaultConfig();
            cfg.MaxTotalMultiplier = 2.0f;

            var shot = new ShotTelemetry(
                launchPosition: new Vec3(0, 0, 0),
                hitPosition: new Vec3(0, 0, 100f),
                shooterVelocity: new Vec3(20f, 0, 0),
                shipVelocity: new Vec3(0, 0, 0),
                targetVelocity: new Vec3(20f, 0, 0),
                isShooterOnShip: false,
                targetKind: TargetKind.CreatureOrDummy);

            var result = BowXpCalculator.Evaluate(shot, cfg);

            Assert.Equal(2.0f, result.FinalMultiplier, 4);
        }
    }
}
