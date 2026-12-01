using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using ConditionalConfigSync;
using HarmonyLib;
using TrueShotXP.Configuration;

namespace TrueShotXP
{
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    [BepInDependency("_shudnal.ConditionalConfigSync", BepInDependency.DependencyFlags.HardDependency)]
    public sealed class TrueShotXPPlugin : BaseUnityPlugin
    {
        public const string PluginGuid = "MsInputMods.TrueShotXP";
        public const string PluginName = "TrueShotXP";
        public const string PluginVersion = "0.1.0";

        internal static ManualLogSource Log { get; private set; } = null!;
        internal static PluginConfig Settings { get; private set; } = null!;
        internal static ConfigSync Sync { get; private set; } = null!;

        private Harmony? _harmony;

        private void Awake()
        {
            Log = Logger;

            Sync = new ConfigSync(PluginGuid)
            {
                DisplayName = PluginName,
                CurrentVersion = PluginVersion,
                MinimumRequiredVersion = PluginVersion,
                ModRequired = true
            };

            Settings = new PluginConfig(Config, Sync);

            _harmony = Harmony.CreateAndPatchAll(Assembly.GetExecutingAssembly(), PluginGuid);
            Log.LogInfo($"{PluginName} v{PluginVersion} loaded and server config sync initialized.");
        }

        private void OnDestroy()
        {
            _harmony?.UnpatchSelf();
        }
    }
}
