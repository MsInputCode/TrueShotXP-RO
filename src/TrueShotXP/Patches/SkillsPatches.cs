using HarmonyLib;
using TrueShotXP.Core;
using TrueShotXP.Tracking;

namespace TrueShotXP.Patches
{
    [HarmonyPatch(typeof(Skills), nameof(Skills.RaiseSkill))]
    internal static class SkillsPatches
    {
        [HarmonyPrefix]
        private static void RaiseSkill_Prefix(Skills __instance, Skills.SkillType skillType, ref float factor)
        {
            ActiveHitContext? hit = ProjectileShotTracker.CurrentHit;
            if (hit == null || skillType != hit.ExpectedSkill)
                return;

            if (Player.m_localPlayer == null || Player.m_localPlayer.GetSkills() != __instance)
                return;

            float vanillaFactor = factor;
            XpBreakdown b = hit.Breakdown;
            factor *= b.FinalMultiplier;

            if (TrueShotXPPlugin.Settings.EnableDebugLogs.Value)
            {
                TrueShotXPPlugin.Log.LogInfo(
                    $"[ShotXP] Target={hit.TargetName} ({hit.TargetKind}) | " +
                    $"Dist={b.ShotDistance:F1}m (+{b.DistanceBonus:F2}x) | " +
                    $"ShooterSpd={b.EffectiveShooterSpeed:F1}m/s (+{b.ShooterMoveBonus:F2}x) | " +
                    $"TargetSpd={b.EffectiveTargetSpeed:F1}m/s (+{b.TargetMoveBonus:F2}x) | " +
                    $"Mult={b.FinalMultiplier:F2}x | " +
                    $"SkillFactor: {vanillaFactor:F3} -> {factor:F3}");
            }
        }
    }
}
