using HarmonyLib;
using TrueShotXP.Core;
using TrueShotXP.Tracking;
using UnityEngine;

namespace TrueShotXP.Patches
{
    [HarmonyPatch(typeof(Projectile))]
    internal static class ProjectilePatches
    {
        [HarmonyPatch(nameof(Projectile.Setup))]
        [HarmonyPostfix]
        private static void Setup_Postfix(Projectile __instance, Character owner)
        {
            XpScalingSettings cfg = TrueShotXPPlugin.Settings.CurrentSettings;
            if (!cfg.ModEnabled)
                return;

            // Only track projectiles fired by the local player (Valheim calculates XP client-side on the shooter)
            if (owner == null || owner != Player.m_localPlayer || owner is not Player localPlayer)
                return;

            if (!ProjectileShotTracker.IsTrackedSkill(__instance.m_skill, cfg))
                return;

            VelocityResolver.CaptureShooterState(
                localPlayer,
                out Vec3 shooterVel,
                out Vec3 shipVel,
                out bool isOnShip);

            Vec3 launchPos = VelocityResolver.ToVec3(__instance.transform.position);

            var state = new ShotLaunchState(
                __instance.m_skill,
                launchPos,
                shooterVel,
                shipVel,
                isOnShip);

            ProjectileShotTracker.RecordLaunch(__instance, state);
        }

        [HarmonyPatch(nameof(Projectile.OnHit))]
        [HarmonyPrefix]
        private static void OnHit_Prefix(
            Projectile __instance,
            Collider? collider,
            Vector3 hitPoint,
            bool water,
            bool ___m_didHit,
            out bool __state)
        {
            __state = false;

            if (water || collider == null || ___m_didHit)
                return;

            XpScalingSettings cfg = TrueShotXPPlugin.Settings.CurrentSettings;
            if (!cfg.ModEnabled)
                return;

            if (!ProjectileShotTracker.TryGetLaunchState(__instance, out ShotLaunchState launch))
                return;

            // Identify what we hit: Character (creatures, bosses, T.W.I.G.) vs constructible ArcheryTarget
            Character? hitCharacter = ResolveHitCharacter(collider);
            ArcheryTarget? archeryTarget = hitCharacter == null
                ? collider.GetComponentInParent<ArcheryTarget>()
                : null;

            if (hitCharacter == null && archeryTarget == null)
                return;

            // Ignore self-hits
            if (hitCharacter != null && hitCharacter == Player.m_localPlayer)
                return;

            TargetKind targetKind = archeryTarget != null
                ? TargetKind.ArcheryTarget
                : TargetKind.CreatureOrDummy;

            Vec3 targetVel = VelocityResolver.CaptureTargetVelocity(hitCharacter);
            Vec3 impactPos = VelocityResolver.ToVec3(hitPoint);

            var telemetry = new ShotTelemetry(
                launch.LaunchPosition,
                impactPos,
                launch.ShooterVelocity,
                launch.ShipVelocity,
                targetVel,
                launch.IsShooterOnShip,
                targetKind);

            XpBreakdown breakdown = BowXpCalculator.Evaluate(in telemetry, cfg);
            string targetLabel = hitCharacter != null
                ? hitCharacter.m_name
                : "ArcheryTarget";

            ProjectileShotTracker.EnterHitScope(
                new ActiveHitContext(launch.SkillType, breakdown, targetLabel, targetKind));
            __state = true;
        }

        [HarmonyPatch(nameof(Projectile.OnHit))]
        [HarmonyFinalizer]
        private static void OnHit_Finalizer(bool __state)
        {
            if (__state)
            {
                ProjectileShotTracker.ExitHitScope();
            }
        }

        private static Character? ResolveHitCharacter(Collider collider)
        {
            IDestructible? destructible = collider.gameObject.GetComponentInParent<IDestructible>();
            if (destructible is Character directChar)
                return directChar;

            return collider.GetComponentInParent<Character>();
        }
    }
}
