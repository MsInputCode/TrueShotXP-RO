using System;
using BepInEx.Configuration;
using ConditionalConfigSync;
using TrueShotXP.Core;

namespace TrueShotXP.Configuration
{
    public sealed class PluginConfig
    {
        private readonly ConfigFile _config;
        private readonly ConfigSync _configSync;

        public ConfigEntry<bool> LockConfiguration { get; }
        public ConfigEntry<bool> ModEnabled { get; }
        public ConfigEntry<bool> IncludeCrossbows { get; }

        public ConfigEntry<float> BasePointBlankMultiplier { get; }
        public ConfigEntry<float> MaxTotalMultiplier { get; }

        public ConfigEntry<bool> Use3DDistance { get; }
        public ConfigEntry<float> DistanceMinMeters { get; }
        public ConfigEntry<float> DistanceMaxMeters { get; }
        public ConfigEntry<float> DistanceMaxBonus { get; }

        public ConfigEntry<float> ShooterMinSpeed { get; }
        public ConfigEntry<float> ShooterMaxSpeed { get; }
        public ConfigEntry<float> ShooterMoveMaxBonus { get; }

        public ConfigEntry<float> TargetMinSpeed { get; }
        public ConfigEntry<float> TargetMaxSpeed { get; }
        public ConfigEntry<float> TargetMoveMaxBonus { get; }

        public ConfigEntry<float> ArcheryTargetBonusScale { get; }

        public ConfigEntry<bool> EnableDebugLogs { get; }

        public XpScalingSettings CurrentSettings { get; private set; } = new XpScalingSettings();

        public PluginConfig(ConfigFile config, ConfigSync configSync)
        {
            _config = config ?? throw new ArgumentNullException(nameof(config));
            _configSync = configSync ?? throw new ArgumentNullException(nameof(configSync));

            // Protected server lock entry
            LockConfiguration = _config.Bind(
                "0. General",
                "LockConfiguration",
                true,
                "When true, all gameplay XP settings are locked and controlled exclusively by server admins.");
            _configSync.AddLockingConfigEntry(LockConfiguration);

            ModEnabled = BindServer(
                "0. General",
                "ModEnabled",
                true,
                "Master switch for TrueShotXP dynamic bow skill scaling.");

            IncludeCrossbows = BindServer(
                "0. General",
                "IncludeCrossbows",
                false,
                "Also apply distance and movement XP multipliers to Crossbows (SkillType.Crossbows).");

            // 1. Baseline & Caps
            BasePointBlankMultiplier = BindServer(
                "1. Baseline & Caps",
                "BasePointBlankMultiplier",
                1.0f,
                new ConfigDescription(
                    "Baseline XP multiplier for stationary point-blank shots (1.0 = vanilla Valheim).",
                    new AcceptableValueRange<float>(0.0f, 5.0f)));

            MaxTotalMultiplier = BindServer(
                "1. Baseline & Caps",
                "MaxTotalMultiplier",
                4.0f,
                new ConfigDescription(
                    "Hard maximum XP multiplier ceiling when distance + shooter speed + target speed all stack.",
                    new AcceptableValueRange<float>(0.5f, 20.0f)));

            // 2. Distance Scaling
            Use3DDistance = BindServer(
                "2. Distance",
                "Use3DDistance",
                true,
                "Measure full 3D Euclidean distance from launch point to impact point (if false, measures horizontal XZ distance only).");

            DistanceMinMeters = BindServer(
                "2. Distance",
                "DistanceMinMeters",
                8.0f,
                new ConfigDescription(
                    "Minimum shot distance (meters) before any distance XP bonus begins.",
                    new AcceptableValueRange<float>(0.0f, 100.0f)));

            DistanceMaxMeters = BindServer(
                "2. Distance",
                "DistanceMaxMeters",
                60.0f,
                new ConfigDescription(
                    "Shot distance (meters) at which the maximum distance XP bonus is reached.",
                    new AcceptableValueRange<float>(1.0f, 250.0f)));

            DistanceMaxBonus = BindServer(
                "2. Distance",
                "DistanceMaxBonus",
                1.5f,
                new ConfigDescription(
                    "Maximum additive XP multiplier bonus awarded at or above DistanceMaxMeters (+1.5 = 2.5x total on a 1.0x base).",
                    new AcceptableValueRange<float>(0.0f, 10.0f)));

            // 3. Shooter Movement
            ShooterMinSpeed = BindServer(
                "3. Shooter Movement",
                "ShooterMinSpeed",
                1.5f,
                new ConfigDescription(
                    "Minimum horizontal (XZ) shooter/mount speed (m/s) required to start earning shooter movement bonus. Forced to 0 while on a ship.",
                    new AcceptableValueRange<float>(0.0f, 20.0f)));

            ShooterMaxSpeed = BindServer(
                "3. Shooter Movement",
                "ShooterMaxSpeed",
                8.0f,
                new ConfigDescription(
                    "Horizontal (XZ) shooter/mount speed (m/s) at which maximum shooter movement bonus is reached.",
                    new AcceptableValueRange<float>(0.5f, 30.0f)));

            ShooterMoveMaxBonus = BindServer(
                "3. Shooter Movement",
                "ShooterMoveMaxBonus",
                0.75f,
                new ConfigDescription(
                    "Maximum additive XP multiplier bonus for shooting while moving on foot or mounted.",
                    new AcceptableValueRange<float>(0.0f, 10.0f)));

            // 4. Target Movement
            TargetMinSpeed = BindServer(
                "4. Target Movement",
                "TargetMinSpeed",
                1.5f,
                new ConfigDescription(
                    "Minimum target speed (m/s) required to start earning target movement bonus. Uses horizontal speed relative to ship when shooter is on a boat.",
                    new AcceptableValueRange<float>(0.0f, 20.0f)));

            TargetMaxSpeed = BindServer(
                "4. Target Movement",
                "TargetMaxSpeed",
                8.0f,
                new ConfigDescription(
                    "Target speed (m/s) at which maximum target movement bonus is reached.",
                    new AcceptableValueRange<float>(0.5f, 30.0f)));

            TargetMoveMaxBonus = BindServer(
                "4. Target Movement",
                "TargetMoveMaxBonus",
                0.75f,
                new ConfigDescription(
                    "Maximum additive XP multiplier bonus for hitting a moving target.",
                    new AcceptableValueRange<float>(0.0f, 10.0f)));

            // 5. Archery Target Piece
            ArcheryTargetBonusScale = BindServer(
                "5. Archery Target",
                "ArcheryTargetBonusScale",
                0.40f,
                new ConfigDescription(
                    "Dampening factor applied to distance & movement bonuses when hitting the constructible Archery Target (since arrows are recoverable). 0.0 = vanilla target XP only, 1.0 = full unscaled bonuses.",
                    new AcceptableValueRange<float>(0.0f, 2.0f)));

            // 6. Local Diagnostics (Client-controlled)
            EnableDebugLogs = _config.Bind(
                "6. Diagnostics",
                "EnableDebugLogs",
                false,
                "Client-local toggle: log detailed distance, velocity, and XP multiplier breakdowns for each arrow hit to the BepInEx console/log.");
            _configSync.AddConfigEntry(EnableDebugLogs, ConfigSyncMode.AlwaysClientControlled);

            RebuildSnapshot();
        }

        private ConfigEntry<T> BindServer<T>(string section, string key, T defaultValue, string description)
        {
            return BindServer(section, key, defaultValue, new ConfigDescription(description));
        }

        private ConfigEntry<T> BindServer<T>(string section, string key, T defaultValue, ConfigDescription description)
        {
            ConfigEntry<T> entry = _config.Bind(section, key, defaultValue, description);
            _configSync.AddConfigEntry(entry, ConfigSyncMode.AlwaysServerControlled);
            entry.SettingChanged += OnAnyGameplaySettingChanged;
            return entry;
        }

        private void OnAnyGameplaySettingChanged(object sender, EventArgs e)
        {
            RebuildSnapshot();
        }

        public void RebuildSnapshot()
        {
            CurrentSettings = new XpScalingSettings
            {
                ModEnabled = ModEnabled.Value,
                IncludeCrossbows = IncludeCrossbows.Value,
                BasePointBlankMultiplier = BasePointBlankMultiplier.Value,
                MaxTotalMultiplier = MaxTotalMultiplier.Value,
                Use3DDistance = Use3DDistance.Value,
                DistanceMinMeters = DistanceMinMeters.Value,
                DistanceMaxMeters = DistanceMaxMeters.Value,
                DistanceMaxBonus = DistanceMaxBonus.Value,
                ShooterMinSpeed = ShooterMinSpeed.Value,
                ShooterMaxSpeed = ShooterMaxSpeed.Value,
                ShooterMoveMaxBonus = ShooterMoveMaxBonus.Value,
                TargetMinSpeed = TargetMinSpeed.Value,
                TargetMaxSpeed = TargetMaxSpeed.Value,
                TargetMoveMaxBonus = TargetMoveMaxBonus.Value,
                ArcheryTargetBonusScale = ArcheryTargetBonusScale.Value
            };
        }
    }
}
