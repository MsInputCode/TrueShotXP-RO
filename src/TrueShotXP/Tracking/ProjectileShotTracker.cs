using System;
using System.Runtime.CompilerServices;
using TrueShotXP.Core;

namespace TrueShotXP.Tracking
{
    internal sealed class ShotLaunchState
    {
        public Skills.SkillType SkillType { get; }
        public Vec3 LaunchPosition { get; }
        public Vec3 ShooterVelocity { get; }
        public Vec3 ShipVelocity { get; }
        public bool IsShooterOnShip { get; }

        public ShotLaunchState(
            Skills.SkillType skillType,
            Vec3 launchPosition,
            Vec3 shooterVelocity,
            Vec3 shipVelocity,
            bool isShooterOnShip)
        {
            SkillType = skillType;
            LaunchPosition = launchPosition;
            ShooterVelocity = shooterVelocity;
            ShipVelocity = shipVelocity;
            IsShooterOnShip = isShooterOnShip;
        }
    }

    internal sealed class ActiveHitContext
    {
        public Skills.SkillType ExpectedSkill { get; }
        public XpBreakdown Breakdown { get; }
        public string TargetName { get; }
        public TargetKind TargetKind { get; }

        public ActiveHitContext(
            Skills.SkillType expectedSkill,
            XpBreakdown breakdown,
            string targetName,
            TargetKind targetKind)
        {
            ExpectedSkill = expectedSkill;
            Breakdown = breakdown;
            TargetName = targetName;
            TargetKind = targetKind;
        }
    }

    internal static class ProjectileShotTracker
    {
        private static readonly ConditionalWeakTable<Projectile, ShotLaunchState> InFlightProjectiles =
            new ConditionalWeakTable<Projectile, ShotLaunchState>();

        [ThreadStatic]
        private static ActiveHitContext? _currentHitContext;

        public static ActiveHitContext? CurrentHit => _currentHitContext;

        public static void RecordLaunch(Projectile projectile, ShotLaunchState state)
        {
            InFlightProjectiles.Remove(projectile);
            InFlightProjectiles.Add(projectile, state);
        }

        public static bool TryGetLaunchState(Projectile projectile, out ShotLaunchState state)
        {
            return InFlightProjectiles.TryGetValue(projectile, out state!);
        }

        public static void EnterHitScope(ActiveHitContext context)
        {
            _currentHitContext = context;
        }

        public static void ExitHitScope()
        {
            _currentHitContext = null;
        }

        public static bool IsTrackedSkill(Skills.SkillType skillType, XpScalingSettings settings)
        {
            if (skillType == Skills.SkillType.Bows)
                return true;

            if (settings.IncludeCrossbows && skillType == Skills.SkillType.Crossbows)
                return true;

            return false;
        }
    }
}
