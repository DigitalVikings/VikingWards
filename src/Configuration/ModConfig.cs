using System;
using System.Collections.Generic;
using BepInEx.Configuration;
using UnityEngine;
using VikingWards.Conduits;
using VikingWards.Effects;

namespace VikingWards.Configuration
{
    public static class ModConfig
    {
        // ==========================================
        // 01 - General
        // ==========================================
        public static ConfigEntry<bool> DynamicRadius = null!;
        public static ConfigEntry<float> WardRadius = null!;

        public static float BaseRadius = 32f;

        // ==========================================
        // 02 - Odin Ward
        // ==========================================
        public static ConfigEntry<bool> OdinLevel0PvPSanctuary = null!;
        public static ConfigEntry<float> OdinTier1StaminaRegenPercent = null!;
        public static ConfigEntry<float> OdinTier1EitrRegenPercent = null!;
        public static ConfigEntry<float> OdinTier2DetectionReductionPercent = null!;
        public static ConfigEntry<float> OdinTier3FallDamageReductionPercent = null!;
        public static ConfigEntry<float> OdinTier4RaidReductionPercent = null!;
        public static ConfigEntry<float> OdinTier5SkillXpBonusPercent = null!;

        // ==========================================
        // 03 - Thor Ward
        // ==========================================
        public static ConfigEntry<float> ThorLevel0MaxCarryWeight = null!;
        public static ConfigEntry<float> ThorTier1PieceArmor = null!;
        public static ConfigEntry<float> ThorTier2MoveSpeedBonusPercent = null!;
        public static ConfigEntry<bool> ThorTier3WeatherImmunity = null!;
        public static ConfigEntry<float> ThorTier4CraftingSpeedBonusPercent = null!;
        public static ConfigEntry<float> ThorTier5CraftingRefundPercent = null!;

        // ==========================================
        // 04 - Frey Ward
        // ==========================================
        public static ConfigEntry<float> FreyLevel0FoodDrainReductionPercent = null!;
        public static ConfigEntry<float> FreyTier1CropGrowthSpeedBonusPercent = null!;
        public static ConfigEntry<bool> FreyTier2FoodFreeze = null!;
        public static ConfigEntry<float> FreyTier3CookingSpeedBonusPercent = null!;
        public static ConfigEntry<float> FreyTier4WindmillSpeedBonusPercent = null!;
        public static ConfigEntry<float> FreyTier5ForagingYieldBonusPercent = null!;

        // ==========================================
        // 05 - Tyr Ward
        // ==========================================
        public static ConfigEntry<float> TyrLevel0StaggerResistancePercent = null!;
        public static ConfigEntry<float> TyrLevel0BlockPowerPercent = null!;
        public static ConfigEntry<float> TyrTier1DamageBonusPercent = null!;
        public static ConfigEntry<float> TyrTier2BodyArmor = null!;
        public static ConfigEntry<float> TyrTier3AttackStaminaEfficiencyPercent = null!;
        public static ConfigEntry<float> TyrTier4HealthOnKill = null!;
        public static ConfigEntry<float> TyrTier4StaminaOnKill = null!;
        public static ConfigEntry<float> TyrTier5EnemySlowPercent = null!;

        // ==========================================
        // 06 - Freya Ward
        // ==========================================
        public static ConfigEntry<float> FreyaLevel0HealthRegenPercent = null!;
        public static ConfigEntry<float> FreyaTier1ProcreationSpeedBonusPercent = null!;
        public static ConfigEntry<float> FreyaTier2HealthRegenPercent = null!;
        public static ConfigEntry<float> FreyaTier3TamingSpeedBonusPercent = null!;
        public static ConfigEntry<int> FreyaTier4ComfortBonus = null!;
        public static ConfigEntry<float> FreyaTier5ToolStaminaEfficiencyPercent = null!;

        public static void Init(ConfigFile config)
        {
            // -------------------------------------------------------------------------
            // Section 01 - General
            // -------------------------------------------------------------------------
            DynamicRadius = BindWithMigration(
                config,
                "01 - General",
                "DynamicRadius",
                false,
                new ConfigDescription(
                    "If true, ward radius scales dynamically with the number of consecrated runes (32m to 68m). If false, the fixed WardRadius value is used.",
                    null,
                    new ConfigurationManagerAttributes { Order = 100, IsAdminOnly = true }
                ),
                legacySection: "General"
            );

            WardRadius = BindWithMigration(
                config,
                "01 - General",
                "WardRadius",
                45f,
                new ConfigDescription(
                    "Radius of the consecrated ward zone in meters (m).",
                    new AcceptableValueRange<float>(32f, 68f),
                    new ConfigurationManagerAttributes { Order = 90, IsAdminOnly = true }
                ),
                legacySection: "General"
            );

            // -------------------------------------------------------------------------
            // Section 02 - Odin Ward
            // -------------------------------------------------------------------------
            OdinLevel0PvPSanctuary = BindWithMigration(
                config,
                "02 - Odin Ward",
                "OdinLevel0PvPSanctuary",
                true,
                new ConfigDescription(
                    "Enforces domestic sanctuary preventing unauthorized players in PvP from building, deconstructing, damaging pieces, or opening doors and containers.",
                    null,
                    new ConfigurationManagerAttributes { Order = 85, IsAdminOnly = true }
                ),
                legacySection: "02 - Odin Ward",
                legacyKey: "OdinTier1PvPSanctuary"
            );

            OdinTier1StaminaRegenPercent = BindWithMigration(
                config,
                "02 - Odin Ward",
                "OdinTier1StaminaRegenPercent",
                15f,
                new ConfigDescription(
                    "Bonus stamina regeneration rate percentage for permitted players inside an active Odin ward at Tier 1 (%).",
                    new AcceptableValueRange<float>(0f, 100f),
                    new ConfigurationManagerAttributes { Order = 70, IsAdminOnly = true }
                ),
                legacySection: "02 - Odin Ward",
                legacyKey: "OdinLevel0StaminaRegenPercent"
            );

            OdinTier1EitrRegenPercent = BindWithMigration(
                config,
                "02 - Odin Ward",
                "OdinTier1EitrRegenPercent",
                15f,
                new ConfigDescription(
                    "Bonus Eitr regeneration rate percentage for permitted players inside an active Odin ward at Tier 1 (%).",
                    new AcceptableValueRange<float>(0f, 100f),
                    new ConfigurationManagerAttributes { Order = 69, IsAdminOnly = true }
                ),
                legacySection: "02 - Odin Ward",
                legacyKey: "OdinLevel0EitrRegenPercent"
            );

            OdinTier2DetectionReductionPercent = BindWithMigration(
                config,
                "02 - Odin Ward",
                "OdinTier2DetectionReductionPercent",
                50f,
                new ConfigDescription(
                    "Percentage reduction in wild roaming creature detection range outside the ward perimeter (%).",
                    new AcceptableValueRange<float>(0f, 100f),
                    new ConfigurationManagerAttributes { Order = 60, IsAdminOnly = true }
                )
            );

            OdinTier3FallDamageReductionPercent = BindWithMigration(
                config,
                "02 - Odin Ward",
                "OdinTier3FallDamageReductionPercent",
                50f,
                new ConfigDescription(
                    "Percentage of fall damage eliminated for permitted players inside the ward perimeter (%).",
                    new AcceptableValueRange<float>(0f, 100f),
                    new ConfigurationManagerAttributes { Order = 50, IsAdminOnly = true }
                )
            );

            OdinTier4RaidReductionPercent = BindWithMigration(
                config,
                "02 - Odin Ward",
                "OdinTier4RaidReductionPercent",
                50f,
                new ConfigDescription(
                    "Percentage chance to deflect or ignore random base raid events targeting this settlement (%).",
                    new AcceptableValueRange<float>(0f, 100f),
                    new ConfigurationManagerAttributes { Order = 40, IsAdminOnly = true }
                )
            );

            OdinTier5SkillXpBonusPercent = BindWithMigration(
                config,
                "02 - Odin Ward",
                "OdinTier5SkillXpBonusPercent",
                30f,
                new ConfigDescription(
                    "Bonus skill XP gain percentage for permitted players inside the ward perimeter (%).",
                    new AcceptableValueRange<float>(0f, 200f),
                    new ConfigurationManagerAttributes { Order = 30, IsAdminOnly = true }
                )
            );

            // -------------------------------------------------------------------------
            // Section 03 - Thor Ward
            // -------------------------------------------------------------------------
            ThorLevel0MaxCarryWeight = BindWithMigration(
                config,
                "03 - Thor Ward",
                "ThorLevel0MaxCarryWeight",
                75f,
                new ConfigDescription(
                    "Flat bonus carry weight capacity in kilograms granted to permitted players inside an active Thor ward at Level 0 (kg).",
                    new AcceptableValueRange<float>(0f, 200f),
                    new ConfigurationManagerAttributes { Order = 80, IsAdminOnly = true }
                )
            );

            ThorTier1PieceArmor = BindWithMigration(
                config,
                "03 - Thor Ward",
                "ThorTier1PieceArmor",
                35f,
                new ConfigDescription(
                    "Flat piece armor points granted to structural pieces inside the ward against all damage types (pts).",
                    new AcceptableValueRange<float>(0f, 200f),
                    new ConfigurationManagerAttributes { Order = 70, IsAdminOnly = true }
                )
            );

            ThorTier2MoveSpeedBonusPercent = BindWithMigration(
                config,
                "03 - Thor Ward",
                "ThorTier2MoveSpeedBonusPercent",
                20f,
                new ConfigDescription(
                    "Bonus movement and sprint speed percentage for permitted players inside the barrier (%).",
                    new AcceptableValueRange<float>(0f, 100f),
                    new ConfigurationManagerAttributes { Order = 60, IsAdminOnly = true }
                )
            );

            ThorTier3WeatherImmunity = BindWithMigration(
                config,
                "03 - Thor Ward",
                "ThorTier3WeatherImmunity",
                true,
                new ConfigDescription(
                    "Immunity to adverse weather debuffs (Freezing, Cold, Wet) and prevents rain from extinguishing fires or decaying wood pieces.",
                    null,
                    new ConfigurationManagerAttributes { Order = 50, IsAdminOnly = true }
                )
            );

            ThorTier4CraftingSpeedBonusPercent = BindWithMigration(
                config,
                "03 - Thor Ward",
                "ThorTier4CraftingSpeedBonusPercent",
                60f,
                new ConfigDescription(
                    "Crafting and station production acceleration percentage for permitted players inside the ward (%).",
                    new AcceptableValueRange<float>(0f, 200f),
                    new ConfigurationManagerAttributes { Order = 40, IsAdminOnly = true }
                )
            );

            ThorTier5CraftingRefundPercent = BindWithMigration(
                config,
                "03 - Thor Ward",
                "ThorTier5CraftingRefundPercent",
                25f,
                new ConfigDescription(
                    "Chance percentage to duplicate or refund materials when crafting items and base structures (%).",
                    new AcceptableValueRange<float>(0f, 100f),
                    new ConfigurationManagerAttributes { Order = 30, IsAdminOnly = true }
                )
            );

            // -------------------------------------------------------------------------
            // Section 04 - Frey Ward
            // -------------------------------------------------------------------------
            FreyLevel0FoodDrainReductionPercent = BindWithMigration(
                config,
                "04 - Frey Ward",
                "FreyLevel0FoodDrainReductionPercent",
                50f,
                new ConfigDescription(
                    "Percentage reduction in food burn and drain rate while inside an active Frey ward at Level 0 (%).",
                    new AcceptableValueRange<float>(0f, 90f),
                    new ConfigurationManagerAttributes { Order = 80, IsAdminOnly = true }
                ),
                legacySection: "04 - Frey Ward",
                legacyKey: "FreyLevel0FoodEffectivenessPercent"
            );

            FreyTier1CropGrowthSpeedBonusPercent = BindWithMigration(
                config,
                "04 - Frey Ward",
                "FreyTier1CropGrowthSpeedBonusPercent",
                50f,
                new ConfigDescription(
                    "Growth speed acceleration percentage for crops, flora, and saplings planted within the ward (%).",
                    new AcceptableValueRange<float>(0f, 200f),
                    new ConfigurationManagerAttributes { Order = 70, IsAdminOnly = true }
                )
            );

            FreyTier2FoodFreeze = BindWithMigration(
                config,
                "04 - Frey Ward",
                "FreyTier2FoodFreeze",
                true,
                new ConfigDescription(
                    "Freezes active food buff decay timers on permitted players while standing inside the ward sphere.",
                    null,
                    new ConfigurationManagerAttributes { Order = 60, IsAdminOnly = true }
                )
            );

            FreyTier3CookingSpeedBonusPercent = BindWithMigration(
                config,
                "04 - Frey Ward",
                "FreyTier3CookingSpeedBonusPercent",
                60f,
                new ConfigDescription(
                    "Processing speed acceleration percentage for cauldrons, fermenters, and cooking stations within the ward (%).",
                    new AcceptableValueRange<float>(0f, 200f),
                    new ConfigurationManagerAttributes { Order = 50, IsAdminOnly = true }
                )
            );

            FreyTier4WindmillSpeedBonusPercent = BindWithMigration(
                config,
                "04 - Frey Ward",
                "FreyTier4WindmillSpeedBonusPercent",
                100f,
                new ConfigDescription(
                    "Processing speed acceleration percentage for windmills within the ward perimeter (%).",
                    new AcceptableValueRange<float>(0f, 300f),
                    new ConfigurationManagerAttributes { Order = 40, IsAdminOnly = true }
                )
            );

            FreyTier5ForagingYieldBonusPercent = BindWithMigration(
                config,
                "04 - Frey Ward",
                "FreyTier5ForagingYieldBonusPercent",
                35f,
                new ConfigDescription(
                    "Bonus produce yield percentage when gathering and harvesting plants and crops (%).",
                    new AcceptableValueRange<float>(0f, 100f),
                    new ConfigurationManagerAttributes { Order = 30, IsAdminOnly = true }
                )
            );

            // -------------------------------------------------------------------------
            // Section 05 - Tyr Ward
            // -------------------------------------------------------------------------
            TyrLevel0StaggerResistancePercent = BindWithMigration(
                config,
                "05 - Tyr Ward",
                "TyrLevel0StaggerResistancePercent",
                35f,
                new ConfigDescription(
                    "Bonus poise and stagger resistance percentage for permitted defenders inside an active Tyr ward at Level 0 (%).",
                    new AcceptableValueRange<float>(0f, 100f),
                    new ConfigurationManagerAttributes { Order = 80, IsAdminOnly = true }
                )
            );

            TyrLevel0BlockPowerPercent = BindWithMigration(
                config,
                "05 - Tyr Ward",
                "TyrLevel0BlockPowerPercent",
                25f,
                new ConfigDescription(
                    "Bonus shield and weapon block power percentage for permitted defenders inside an active Tyr ward at Level 0 (%).",
                    new AcceptableValueRange<float>(0f, 100f),
                    new ConfigurationManagerAttributes { Order = 79, IsAdminOnly = true }
                )
            );

            TyrTier1DamageBonusPercent = BindWithMigration(
                config,
                "05 - Tyr Ward",
                "TyrTier1DamageBonusPercent",
                20f,
                new ConfigDescription(
                    "Bonus physical damage percentage dealt by permitted defenders while inside the ward boundary (%).",
                    new AcceptableValueRange<float>(0f, 100f),
                    new ConfigurationManagerAttributes { Order = 70, IsAdminOnly = true }
                )
            );

            TyrTier2BodyArmor = BindWithMigration(
                config,
                "05 - Tyr Ward",
                "TyrTier2BodyArmor",
                25f,
                new ConfigDescription(
                    "Flat body armor points granted to permitted defenders inside the ward boundary (pts).",
                    new AcceptableValueRange<float>(0f, 100f),
                    new ConfigurationManagerAttributes { Order = 60, IsAdminOnly = true }
                )
            );

            TyrTier3AttackStaminaEfficiencyPercent = BindWithMigration(
                config,
                "05 - Tyr Ward",
                "TyrTier3AttackStaminaEfficiencyPercent",
                35f,
                new ConfigDescription(
                    "Weapon attack stamina efficiency percentage for permitted defenders (%).",
                    new AcceptableValueRange<float>(0f, 100f),
                    new ConfigurationManagerAttributes { Order = 50, IsAdminOnly = true }
                )
            );

            TyrTier4HealthOnKill = BindWithMigration(
                config,
                "05 - Tyr Ward",
                "TyrTier4HealthOnKill",
                25f,
                new ConfigDescription(
                    "Flat health points restored to permitted defenders upon slaying an enemy inside the ward (HP).",
                    new AcceptableValueRange<float>(0f, 100f),
                    new ConfigurationManagerAttributes { Order = 40, IsAdminOnly = true }
                )
            );

            TyrTier4StaminaOnKill = BindWithMigration(
                config,
                "05 - Tyr Ward",
                "TyrTier4StaminaOnKill",
                25f,
                new ConfigDescription(
                    "Flat stamina points restored to permitted defenders upon slaying an enemy inside the ward (pts).",
                    new AcceptableValueRange<float>(0f, 200f),
                    new ConfigurationManagerAttributes { Order = 39, IsAdminOnly = true }
                )
            );

            TyrTier5EnemySlowPercent = BindWithMigration(
                config,
                "05 - Tyr Ward",
                "TyrTier5EnemySlowPercent",
                35f,
                new ConfigDescription(
                    "Continuous movement speed slow debuff percentage applied to hostile creatures inside the ward (%).",
                    new AcceptableValueRange<float>(0f, 90f),
                    new ConfigurationManagerAttributes { Order = 30, IsAdminOnly = true }
                )
            );

            // -------------------------------------------------------------------------
            // Section 06 - Freya Ward
            // -------------------------------------------------------------------------
            FreyaLevel0HealthRegenPercent = BindWithMigration(
                config,
                "06 - Freya Ward",
                "FreyaLevel0HealthRegenPercent",
                100f,
                new ConfigDescription(
                    "Bonus health regeneration rate percentage for permitted players inside an active Freya ward at Level 0 (%).",
                    new AcceptableValueRange<float>(0f, 300f),
                    new ConfigurationManagerAttributes { Order = 80, IsAdminOnly = true }
                )
            );

            FreyaTier1ProcreationSpeedBonusPercent = BindWithMigration(
                config,
                "06 - Freya Ward",
                "FreyaTier1ProcreationSpeedBonusPercent",
                60f,
                new ConfigDescription(
                    "Procreation and mating speed acceleration percentage for tamed animals within the ward (%).",
                    new AcceptableValueRange<float>(0f, 200f),
                    new ConfigurationManagerAttributes { Order = 70, IsAdminOnly = true }
                )
            );

            FreyaTier2HealthRegenPercent = BindWithMigration(
                config,
                "06 - Freya Ward",
                "FreyaTier2HealthRegenPercent",
                150f,
                new ConfigDescription(
                    "Accelerated healing surge health regeneration percentage for permitted players inside the perimeter (%).",
                    new AcceptableValueRange<float>(0f, 300f),
                    new ConfigurationManagerAttributes { Order = 60, IsAdminOnly = true }
                )
            );

            FreyaTier3TamingSpeedBonusPercent = BindWithMigration(
                config,
                "06 - Freya Ward",
                "FreyaTier3TamingSpeedBonusPercent",
                80f,
                new ConfigDescription(
                    "Taming progress speed acceleration percentage for wild beasts inside the ward (%).",
                    new AcceptableValueRange<float>(0f, 300f),
                    new ConfigurationManagerAttributes { Order = 50, IsAdminOnly = true }
                )
            );

            FreyaTier4ComfortBonus = BindWithMigration(
                config,
                "06 - Freya Ward",
                "FreyaTier4ComfortBonus",
                3,
                new ConfigDescription(
                    "Flat bonus comfort level added to the settlement while within the ward sphere (pts).",
                    new AcceptableValueRange<int>(0, 10),
                    new ConfigurationManagerAttributes { Order = 40, IsAdminOnly = true }
                )
            );

            FreyaTier5ToolStaminaEfficiencyPercent = BindWithMigration(
                config,
                "06 - Freya Ward",
                "FreyaTier5ToolStaminaEfficiencyPercent",
                60f,
                new ConfigDescription(
                    "Tool stamina efficiency percentage (hammer, hoe, cultivator, axes, pickaxes) within the perimeter (%).",
                    new AcceptableValueRange<float>(0f, 200f),
                    new ConfigurationManagerAttributes { Order = 30, IsAdminOnly = true }
                )
            );

            // Hook change events to refresh active wards and player stats
            WardRadius.SettingChanged += OnWardSettingChanged;
            DynamicRadius.SettingChanged += OnWardSettingChanged;

            OdinTier1StaminaRegenPercent.SettingChanged += OnWardSettingChanged;
            OdinTier1EitrRegenPercent.SettingChanged += OnWardSettingChanged;
            ThorLevel0MaxCarryWeight.SettingChanged += OnWardSettingChanged;
            ThorTier2MoveSpeedBonusPercent.SettingChanged += OnWardSettingChanged;
            ThorTier5CraftingRefundPercent.SettingChanged += OnWardSettingChanged;
            FreyTier5ForagingYieldBonusPercent.SettingChanged += OnWardSettingChanged;
            TyrLevel0StaggerResistancePercent.SettingChanged += OnWardSettingChanged;
            TyrLevel0BlockPowerPercent.SettingChanged += OnWardSettingChanged;
            TyrTier1DamageBonusPercent.SettingChanged += OnWardSettingChanged;
            TyrTier3AttackStaminaEfficiencyPercent.SettingChanged += OnWardSettingChanged;
            TyrTier4HealthOnKill.SettingChanged += OnWardSettingChanged;
            TyrTier4StaminaOnKill.SettingChanged += OnWardSettingChanged;
            FreyaLevel0HealthRegenPercent.SettingChanged += OnWardSettingChanged;
            FreyaTier2HealthRegenPercent.SettingChanged += OnWardSettingChanged;
            FreyaTier5ToolStaminaEfficiencyPercent.SettingChanged += OnWardSettingChanged;
        }

        private static void OnWardSettingChanged(object? sender, EventArgs e)
        {
            WardConduitManager.RefreshAllWards();
            if (Player.m_localPlayer != null)
            {
                WardStatSyncService.UpdatePlayerStats(Player.m_localPlayer);
            }
        }

        private static ConfigEntry<T> BindWithMigration<T>(
            ConfigFile config,
            string section,
            string key,
            T defaultValue,
            ConfigDescription description,
            string? legacySection = null,
            string? legacyKey = null)
        {
            T valueToUse = defaultValue;

            if (!string.IsNullOrEmpty(legacySection))
            {
                string oldKey = legacyKey ?? key;
                var oldDefinition = new ConfigDefinition(legacySection, oldKey);
                if (config.TryGetEntry<T>(oldDefinition, out var existingOldEntry))
                {
                    valueToUse = existingOldEntry.Value;
                }
            }

            return config.Bind(section, key, valueToUse, description);
        }

        public static float GetWardRadius(int runeCount = 0)
        {
            if (DynamicRadius != null && DynamicRadius.Value)
            {
                return GetRadiusForRuneCount(runeCount);
            }
            return WardRadius?.Value ?? 45f;
        }

        public static float GetRadiusForRuneCount(int count)
        {
            return count switch
            {
                <= 0 => 32f,
                1 => 38f,
                2 => 44f,
                3 => 50f,
                4 => 58f,
                _ => 68f
            };
        }

        public static string GetDeityBaselineTitle(DeityType deity)
        {
            return deity switch
            {
                DeityType.Odin => "Aegis of the Allfather",
                DeityType.Thor => "Thor's Vigor",
                DeityType.Frey => "Vanir's Hearth",
                DeityType.Tyr => "Martial Stance",
                DeityType.Freya => "Sylvan Grace",
                _ => "Unconsecrated"
            };
        }

        public static string GetDeityBaselineDescription(DeityType deity)
        {
            return deity switch
            {
                DeityType.Odin => "Domestic sanctuary and PvP immunity against unauthorized players within the ward perimeter",
                DeityType.Thor => $"+{ThorLevel0MaxCarryWeight.Value:F0} kg Max Carry Weight capacity",
                DeityType.Frey => $"Food consumption drains {FreyLevel0FoodDrainReductionPercent.Value:F0}% slower while inside the ward",
                DeityType.Tyr => $"+{TyrLevel0StaggerResistancePercent.Value:F0}% Stagger Resistance and +{TyrLevel0BlockPowerPercent.Value:F0}% Block Power",
                DeityType.Freya => $"+{FreyaLevel0HealthRegenPercent.Value:F0}% Health Regeneration rate",
                _ => "No baseline blessing active."
            };
        }

        public static Color GetDeityColor(DeityType deity)
        {
            return deity switch
            {
                DeityType.Odin => new Color(0.35f, 0.65f, 1.00f, 1f),    // Sapphire Blue (Wisdom)
                DeityType.Thor => new Color(1.00f, 0.82f, 0.15f, 1f),    // Lightning Gold (Storms & Thunder)
                DeityType.Frey => new Color(0.30f, 0.88f, 0.45f, 1f),    // Harvest Emerald (Fertility & Bounty)
                DeityType.Tyr => new Color(0.95f, 0.25f, 0.25f, 1f),     // Martial Crimson (Valor & War)
                DeityType.Freya => new Color(0.95f, 0.35f, 0.70f, 1f),   // Sylvan Rose (Life & Love)
                _ => Color.white
            };
        }
    }
}
