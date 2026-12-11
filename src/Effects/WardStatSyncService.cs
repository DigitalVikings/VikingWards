using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;
using VikingLib.Combat;
using VikingLib.Stats;
using VikingLib.StatusEffects;
using VikingWards.Configuration;
using VikingWards.Conduits;

namespace VikingWards.Effects
{
    public static class WardStatSyncService
    {
        public const string OwnerKey = "VikingWards";
        public const string BitingFettersId = "SE_VW_BitingFetters";

        private static readonly int s_bitingFettersHash = BitingFettersId.GetStableHashCode();
        private static readonly AccessTools.FieldRef<StatusEffect, float> s_statusEffectTimeRef =
            AccessTools.FieldRefAccess<StatusEffect, float>("m_time");
        private const float BitingFettersDuration = 1.5f;
        private static bool s_statusEffectsRegistered;

        public static void RegisterStatusEffects()
        {
            if (s_statusEffectsRegistered) return;
            s_statusEffectsRegistered = true;

            float defaultSlow = Mathf.Clamp((ModConfig.TyrTier5EnemySlowPercent?.Value ?? 35f) / 100f, 0f, 0.95f);

            StatusEffectBuilder.Create(BitingFettersId)
                .WithName("Biting Fetters")
                .WithTooltip("Bound by Tyr's iron runes; movement speed is reduced.")
                .WithIcon(StatusEffectIconFactory.GetCrippleIcon())
                .AsMultiSlice(SliceAggregationMode.Max, maxSlices: 1, defaultSliceValue: defaultSlow, defaultDuration: BitingFettersDuration)
                .WithSliceMultiplier(CharacterStats.JogSpeed, slow => Mathf.Clamp(1.0f - slow, 0.05f, 1.0f), "Tyr Biting Fetters")
                .WithSliceMultiplier(CharacterStats.SwimSpeed, slow => Mathf.Clamp(1.0f - slow, 0.05f, 1.0f), "Tyr Biting Fetters")
                .WithSliceIconFormat(SliceIconFormat.NegativePercent)
                .BuildAndRegister();
        }

        public static void ApplyOrRefreshBitingFetters(Character character, float slowFraction)
        {
            if (character == null || character.IsDead()) return;

            float clampedSlow = Mathf.Clamp(slowFraction, 0f, 0.95f);
            if (clampedSlow <= 0.001f) return;

            if (!s_statusEffectsRegistered)
            {
                RegisterStatusEffects();
            }

            var seman = character.GetSEMan();
            if (seman == null) return;

            var existing = seman.GetStatusEffect(s_bitingFettersHash);
            if (existing is VikingStatusEffect vse &&
                vse.Slices.Count == 1 &&
                Mathf.Abs(vse.TotalSliceValue - clampedSlow) < 0.001f)
            {
                // Zero-allocation in-place timer refresh while creature remains inside the ward
                vse.Slices[0].DurationRemaining = BitingFettersDuration;
                s_statusEffectTimeRef(vse) = 0f;
                return;
            }

            StatusEffectRegistry.ApplySlice(character, BitingFettersId, clampedSlow, BitingFettersDuration);
        }

        public static void UpdatePlayerStats(Player player)
        {
            if (player == null) return;

            var mods = new List<StatModifier>();

            // --- ODIN CONDUIT ---
            // Level 0: Aegis of the Allfather (PvP Sanctuary & Domestic Protection, handled in patches)
            if (WardConduitManager.IsPlayerInsideActiveWard(player, DeityType.Odin, 1))
            {
                // Tier 1: Mimir's Well (+15% Stamina Regen, +15% Eitr Regen)
                float stamBonus = (ModConfig.OdinTier1StaminaRegenPercent?.Value ?? 15f) / 100f;
                if (stamBonus > 0f)
                {
                    mods.Add(StatModifier.Increased(CharacterStats.StaminaRegen, stamBonus, "Odin Wisdom Stamina", owner: OwnerKey));
                }
                float eitrBonus = (ModConfig.OdinTier1EitrRegenPercent?.Value ?? 15f) / 100f;
                if (eitrBonus > 0f)
                {
                    mods.Add(StatModifier.Increased(CharacterStats.EitrRegen, eitrBonus, "Odin Wisdom Eitr", owner: OwnerKey));
                }
            }

            // --- THOR CONDUIT ---
            if (WardConduitManager.IsPlayerInsideActiveWard(player, DeityType.Thor, 0))
            {
                // Level 0: Thor's Vigor (+75 kg Carry Weight)
                float carry = ModConfig.ThorLevel0MaxCarryWeight?.Value ?? 75f;
                if (carry > 0f)
                {
                    mods.Add(StatModifier.Flat(CharacterStats.MaxCarryWeight, carry, "Thor Vigor", owner: OwnerKey));
                }
            }
            if (WardConduitManager.IsPlayerInsideActiveWard(player, DeityType.Thor, 2))
            {
                // Tier 2: Charged Stride (+20% move speed; JogSpeed ONLY since Sprint/Walk/Crouch inherit JogSpeed)
                float speed = (ModConfig.ThorTier2MoveSpeedBonusPercent?.Value ?? 20f) / 100f;
                if (speed > 0f)
                {
                    mods.Add(StatModifier.Increased(CharacterStats.JogSpeed, speed, "Thor Charged Stride", owner: OwnerKey));
                }
            }
            if (WardConduitManager.IsPlayerInsideActiveWard(player, DeityType.Thor, 5))
            {
                // Tier 5: Forge of Thrudvang (+25% material save / CraftingYield)
                float yield = (ModConfig.ThorTier5CraftingRefundPercent?.Value ?? 25f) / 100f;
                if (yield > 0f)
                {
                    mods.Add(StatModifier.Increased(CharacterStats.CraftingYield, yield, "Thor Forge of Thrudvang", owner: OwnerKey));
                }
            }

            // --- FREY CONDUIT ---
            // Level 0: Vanir's Hearth (50% slowed food consumption, handled in PlayerFoodWardPatch)
            if (WardConduitManager.IsPlayerInsideActiveWard(player, DeityType.Frey, 5))
            {
                // Tier 5: Feast of Skirnir (+35% Foraging Yield)
                float forYield = (ModConfig.FreyTier5ForagingYieldBonusPercent?.Value ?? 35f) / 100f;
                if (forYield > 0f)
                {
                    mods.Add(StatModifier.Increased(CharacterStats.ForagingYield, forYield, "Frey Feast of Skirnir", owner: OwnerKey));
                }
            }

            // --- TYR CONDUIT ---
            if (WardConduitManager.IsPlayerInsideActiveWard(player, DeityType.Tyr, 0))
            {
                // Level 0: Martial Stance (+35% Stagger Resistance, +25% Block Power)
                float stagRes = (ModConfig.TyrLevel0StaggerResistancePercent?.Value ?? 35f) / 100f;
                if (stagRes > 0f)
                {
                    mods.Add(StatModifier.Increased(CharacterStats.StaggerResistance, stagRes, "Tyr Stagger Resistance", owner: OwnerKey));
                }
                float blockPwr = (ModConfig.TyrLevel0BlockPowerPercent?.Value ?? 25f) / 100f;
                if (blockPwr > 0f)
                {
                    mods.Add(StatModifier.Increased(CharacterStats.BlockPowerMultiplier, blockPwr, "Tyr Block Power", owner: OwnerKey));
                }
            }
            if (WardConduitManager.IsPlayerInsideActiveWard(player, DeityType.Tyr, 1))
            {
                // Tier 1: Vanguard Stance (+20% physical damage)
                float dmg = (ModConfig.TyrTier1DamageBonusPercent?.Value ?? 20f) / 100f;
                if (dmg > 0f)
                {
                    mods.Add(StatModifier.Increased(CharacterStats.DamagePhysical, dmg, "Tyr Vanguard Stance", owner: OwnerKey));
                }
            }
            if (WardConduitManager.IsPlayerInsideActiveWard(player, DeityType.Tyr, 2))
            {
                // Tier 2: Shieldwall Rite (+25 Flat Body Armor)
                float armor = ModConfig.TyrTier2BodyArmor?.Value ?? 25f;
                if (armor > 0f)
                {
                    mods.Add(StatModifier.Flat(CharacterStats.BodyArmor, armor, "Tyr Shieldwall Rite", owner: OwnerKey));
                }
            }
            if (WardConduitManager.IsPlayerInsideActiveWard(player, DeityType.Tyr, 3))
            {
                // Tier 3: Unyielding Endurance (+35% Attack Stamina Efficiency)
                float eff = (ModConfig.TyrTier3AttackStaminaEfficiencyPercent?.Value ?? 35f) / 100f;
                if (eff > 0f)
                {
                    mods.Add(StatModifier.Increased(CharacterStats.MeleeStaminaEfficiency, eff, "Tyr Endurance", owner: OwnerKey));
                    mods.Add(StatModifier.Increased(CharacterStats.RangedStaminaEfficiency, eff, "Tyr Endurance", owner: OwnerKey));
                }
            }
            if (WardConduitManager.IsPlayerInsideActiveWard(player, DeityType.Tyr, 4))
            {
                // Tier 4: Tyr's Judgment (+25 HP, +25 Stam on Kill)
                float hpKill = ModConfig.TyrTier4HealthOnKill?.Value ?? 25f;
                float stamKill = ModConfig.TyrTier4StaminaOnKill?.Value ?? 25f;
                if (hpKill > 0f)
                {
                    mods.Add(StatModifier.Flat(CharacterStats.HealthOnKill, hpKill, "Tyr Judgment HP", owner: OwnerKey));
                }
                if (stamKill > 0f)
                {
                    mods.Add(StatModifier.Flat(CharacterStats.StaminaOnKill, stamKill, "Tyr Judgment Stamina", owner: OwnerKey));
                }
            }

            // --- FREYA CONDUIT ---
            if (WardConduitManager.IsPlayerInsideActiveWard(player, DeityType.Freya, 0))
            {
                // Level 0: Sylvan Grace (+100% Health Regen)
                float baseRegen = (ModConfig.FreyaLevel0HealthRegenPercent?.Value ?? 100f) / 100f;
                if (baseRegen > 0f)
                {
                    mods.Add(StatModifier.Increased(CharacterStats.HealthRegen, baseRegen, "Freya's Ward: Sylvan Grace", owner: OwnerKey));
                }
            }
            if (WardConduitManager.IsPlayerInsideActiveWard(player, DeityType.Freya, 2))
            {
                // Tier 2: Sylvan Shelter (+150% Health Regen)
                float regen = (ModConfig.FreyaTier2HealthRegenPercent?.Value ?? 150f) / 100f;
                if (regen > 0f)
                {
                    mods.Add(StatModifier.Increased(CharacterStats.HealthRegen, regen, "Freya's Ward: Sylvan Shelter", owner: OwnerKey));
                }
            }
            if (WardConduitManager.IsPlayerInsideActiveWard(player, DeityType.Freya, 5))
            {
                // Tier 5: Sanctuary of Folkvangr (+60% Tool Stamina Efficiency)
                float toolEff = (ModConfig.FreyaTier5ToolStaminaEfficiencyPercent?.Value ?? 60f) / 100f;
                if (toolEff > 0f)
                {
                    mods.Add(StatModifier.Increased(CharacterStats.ToolStaminaEfficiency, toolEff, "Freya Folkvangr", owner: OwnerKey));
                }
            }

            // Atomic writeback to VikingLib
            CharacterStatManager.ReplaceModifiersByOwner(player, OwnerKey, mods);
        }
    }
}
