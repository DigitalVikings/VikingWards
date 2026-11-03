using System.Collections.Generic;
using UnityEngine;
using VikingLib.Combat;
using VikingLib.Stats;
using VikingWards.Configuration;
using VikingWards.Conduits;

namespace VikingWards.Effects
{
    public static class WardStatSyncService
    {
        public const string OwnerKey = "VikingWards";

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
                // Tier 2: Charged Stride (+20% move speed)
                float speed = (ModConfig.ThorTier2MoveSpeedBonusPercent?.Value ?? 20f) / 100f;
                if (speed > 0f)
                {
                    mods.Add(StatModifier.Increased(CharacterStats.RunSpeed, speed, "Thor Charged Stride", owner: OwnerKey));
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
                    mods.Add(StatModifier.Increased(CharacterStats.HealthRegen, baseRegen, "Freya Grace Health Regen", owner: OwnerKey));
                }
            }
            if (WardConduitManager.IsPlayerInsideActiveWard(player, DeityType.Freya, 2))
            {
                // Tier 2: Sylvan Shelter (+150% Health Regen)
                float regen = (ModConfig.FreyaTier2HealthRegenPercent?.Value ?? 150f) / 100f;
                if (regen > 0f)
                {
                    mods.Add(StatModifier.Increased(CharacterStats.HealthRegen, regen, "Freya Sylvan Shelter", owner: OwnerKey));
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
