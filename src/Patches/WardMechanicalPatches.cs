using System;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;
using VikingWards.Configuration;
using VikingWards.Conduits;
using VikingWards.Effects;

namespace VikingWards.Patches
{
    // ==========================================
    // 1. WearNTear (Thor T1 Armor & Storm Weather Decay, Odin L0 PvP Sanctuary)
    // ==========================================
    [HarmonyPatch(typeof(WearNTear))]
    public static class WearNTearWardPatch
    {
        [HarmonyPatch(nameof(WearNTear.Damage))]
        [HarmonyPrefix]
        public static void Damage_Prefix(WearNTear __instance, ref HitData hit)
        {
            if (__instance == null || hit == null) return;
            Vector3 pos = __instance.transform.position;

            // Odin Level 0: PvP sanctuary against unauthorized player base destruction
            if (ModConfig.OdinLevel0PvPSanctuary?.Value ?? true)
            {
                if (hit.GetAttacker() is Player attackingPlayer)
                {
                    foreach (var area in WardConduitManager.GetAllAreas())
                    {
                        if (area == null || !WardConduitManager.IsAreaEnabled(area)) continue;
                        if (WardConduitManager.GetActiveGod(area) != DeityType.Odin) continue;

                        float r = WardConduitManager.CalculateRadius(area);
                        if (Vector3.Distance(pos, area.transform.position) <= r)
                        {
                            if (!WardConduitManager.IsPlayerPermitted(area, attackingPlayer.GetPlayerID()))
                            {
                                // Deny piece damage from unauthorized player
                                hit.m_damage = default;
                                return;
                            }
                        }
                    }
                }
            }

            // Thor Tier 1: Configurable Flat Piece Armor
            if (WardConduitManager.IsPositionInsideActiveWard(pos, DeityType.Thor, 1))
            {
                float armor = ModConfig.ThorTier1PieceArmor?.Value ?? 35f;
                if (armor > 0f)
                {
                    hit.ApplyArmor(armor);
                }
            }
        }

        [HarmonyPatch(nameof(WearNTear.IsWet))]
        [HarmonyPostfix]
        public static void IsWet_Postfix(WearNTear __instance, ref bool __result)
        {
            // Thor Tier 3: Rain and weather cannot decay wood pieces
            if (__result && (ModConfig.ThorTier3WeatherImmunity?.Value ?? true) &&
                WardConduitManager.IsPositionInsideActiveWard(__instance.transform.position, DeityType.Thor, 3))
            {
                __result = false;
            }
        }
    }

    // ==========================================
    // 2. Fireplace (Thor T3: Storms never extinguish fires)
    // ==========================================
    [HarmonyPatch(typeof(Fireplace))]
    public static class FireplaceWardPatch
    {
        [HarmonyPatch("CheckWet")]
        [HarmonyPrefix]
        public static bool CheckWet_Prefix(Fireplace __instance)
        {
            if (__instance == null) return true;
            if ((ModConfig.ThorTier3WeatherImmunity?.Value ?? true) &&
                WardConduitManager.IsPositionInsideActiveWard(__instance.transform.position, DeityType.Thor, 3))
            {
                // Rain and storms cannot extinguish fires under Thor's ward
                return false;
            }
            return true;
        }
    }

    // ==========================================
    // 3. EnvMan (Thor T3: Weather Immunity - Freezing, Cold, Wet)
    // ==========================================
    [HarmonyPatch(typeof(EnvMan))]
    public static class EnvManWardPatch
    {
        [HarmonyPatch("CalculateCold")]
        [HarmonyPostfix]
        public static void CalculateCold_Postfix(ref bool __result)
        {
            if (__result && (ModConfig.ThorTier3WeatherImmunity?.Value ?? true) && Player.m_localPlayer != null)
            {
                if (WardConduitManager.IsPlayerInsideActiveWard(Player.m_localPlayer, DeityType.Thor, 3))
                {
                    __result = false;
                }
            }
        }

        [HarmonyPatch("CalculateFreezing")]
        [HarmonyPostfix]
        public static void CalculateFreezing_Postfix(ref bool __result)
        {
            if (__result && (ModConfig.ThorTier3WeatherImmunity?.Value ?? true) && Player.m_localPlayer != null)
            {
                if (WardConduitManager.IsPlayerInsideActiveWard(Player.m_localPlayer, DeityType.Thor, 3))
                {
                    __result = false;
                }
            }
        }

        [HarmonyPatch("CalculateWet")]
        [HarmonyPostfix]
        public static void CalculateWet_Postfix(ref bool __result)
        {
            if (__result && (ModConfig.ThorTier3WeatherImmunity?.Value ?? true) && Player.m_localPlayer != null)
            {
                if (WardConduitManager.IsPlayerInsideActiveWard(Player.m_localPlayer, DeityType.Thor, 3))
                {
                    __result = false;
                }
            }
        }
    }

    // ==========================================
    // 4. Character / Player Fall Damage (Odin T3) & Odin L0 PvP Immunity
    // ==========================================
    [HarmonyPatch(typeof(Character))]
    public static class CharacterWardPatch
    {
        [HarmonyPatch(nameof(Character.Damage))]
        [HarmonyPrefix]
        public static void Damage_Prefix(Character __instance, HitData hit)
        {
            if (__instance == null || hit == null) return;

            // Odin Level 0: PvP sanctuary against unauthorized player attack on permitted players
            if (__instance is Player victimPlayer && (ModConfig.OdinLevel0PvPSanctuary?.Value ?? true))
            {
                if (hit.GetAttacker() is Player attackingPlayer && attackingPlayer != victimPlayer)
                {
                    foreach (var area in WardConduitManager.GetAllAreas())
                    {
                        if (area == null || !WardConduitManager.IsAreaEnabled(area)) continue;
                        if (WardConduitManager.GetActiveGod(area) != DeityType.Odin) continue;

                        float r = WardConduitManager.CalculateRadius(area);
                        if (Vector3.Distance(victimPlayer.transform.position, area.transform.position) <= r)
                        {
                            if (WardConduitManager.IsPlayerPermitted(area, victimPlayer.GetPlayerID()) &&
                                !WardConduitManager.IsPlayerPermitted(area, attackingPlayer.GetPlayerID()))
                            {
                                // Unauthorized player cannot deal PvP damage to permitted defenders
                                hit.m_damage = default;
                                return;
                            }
                        }
                    }
                }
            }

            // Odin Tier 3: Configurable Fall Damage Reduction
            if (hit.m_hitType == HitData.HitType.Fall)
            {
                if (__instance is Player player && WardConduitManager.IsPlayerInsideActiveWard(player, DeityType.Odin, 3))
                {
                    float reduction = Mathf.Clamp01((ModConfig.OdinTier3FallDamageReductionPercent?.Value ?? 50f) / 100f);
                    hit.m_damage.m_damage *= (1f - reduction);
                    return;
                }
            }
        }
    }

    // ==========================================
    // 5. MonsterAI (Tyr T5 Slow Field) & BaseAI (Odin T2 Aggro Cloak)
    // ==========================================
    [HarmonyPatch(typeof(MonsterAI))]
    public static class MonsterAIWardPatch
    {
        private static readonly AccessTools.FieldRef<BaseAI, Character> s_characterRef =
            AccessTools.FieldRefAccess<BaseAI, Character>("m_character");

        private static readonly AccessTools.FieldRef<BaseAI, ZNetView> s_nviewRef =
            AccessTools.FieldRefAccess<BaseAI, ZNetView>("m_nview");

        [HarmonyPatch(nameof(MonsterAI.UpdateAI))]
        [HarmonyPrefix]
        public static void UpdateAI_Prefix(MonsterAI __instance)
        {
            if (__instance == null) return;
            var nview = s_nviewRef(__instance);
            if (nview == null || !nview.IsValid() || !nview.IsOwner()) return;

            var character = s_characterRef(__instance);
            if (character == null || character.IsDead() || character.IsTamed() || character.IsPlayer()) return;

            // Tyr Tier 5 (Biting Fetters): Apply/refresh short-duration VikingLib slow debuff while inside ward
            if (WardConduitManager.IsPositionInsideActiveWard(__instance.transform.position, DeityType.Tyr, 5))
            {
                float slowFraction = Mathf.Clamp01((ModConfig.TyrTier5EnemySlowPercent?.Value ?? 35f) / 100f);
                if (slowFraction > 0f)
                {
                    WardStatSyncService.ApplyOrRefreshBitingFetters(character, slowFraction);
                }
            }
        }
    }

    [HarmonyPatch(typeof(BaseAI))]
    public static class BaseAIWardPatch
    {
        [HarmonyPatch(nameof(BaseAI.CanSeeTarget), new Type[] { typeof(Character) })]
        [HarmonyPostfix]
        public static void CanSeeTarget_Postfix(BaseAI __instance, Character target, ref bool __result)
        {
            if (__result && target is Player player)
            {
                // Odin Tier 2: Configurable reduced detection range against wild roaming creatures
                if (WardConduitManager.IsPlayerInsideActiveWard(player, DeityType.Odin, 2))
                {
                    float dist = Vector3.Distance(__instance.transform.position, player.transform.position);
                    float baseRange = __instance.m_viewRange;
                    float reduction = Mathf.Clamp01((ModConfig.OdinTier2DetectionReductionPercent?.Value ?? 50f) / 100f);
                    if (dist > (baseRange * (1f - reduction)))
                    {
                        __result = false; // Cloaked by Odin's shroud
                    }
                }
            }
        }
    }

    // ==========================================
    // 6. RandEventSystem (Odin T4: Configurable Raid Frequency Reduction)
    // ==========================================
    [HarmonyPatch(typeof(RandEventSystem))]
    public static class RandEventWardPatch
    {
        [HarmonyPatch("GetValidEventPoints")]
        [HarmonyPostfix]
        public static void GetValidEventPoints_Postfix(RandomEvent ev, List<RandEventSystem.PlayerEventData> characters, ref List<Vector3> __result)
        {
            if (__result == null || __result.Count == 0) return;

            var filtered = new List<Vector3>(__result.Count);
            foreach (var point in __result)
            {
                if (WardConduitManager.IsPositionInsideActiveWard(point, DeityType.Odin, 4))
                {
                    float reduction = Mathf.Clamp01((ModConfig.OdinTier4RaidReductionPercent?.Value ?? 50f) / 100f);
                    if (UnityEngine.Random.value < reduction)
                    {
                        continue;
                    }
                }
                filtered.Add(point);
            }
            __result = filtered;
        }
    }

    // ==========================================
    // 7. Plant Growth (Frey T1: Configurable Faster Crops)
    // ==========================================
    [HarmonyPatch(typeof(Plant))]
    public static class PlantWardPatch
    {
        [HarmonyPatch("TimeSincePlanted")]
        [HarmonyPostfix]
        public static void TimeSincePlanted_Postfix(Plant __instance, ref double __result)
        {
            if (__instance == null) return;
            // Frey Tier 1: Configurable faster crop growth
            if (WardConduitManager.IsPositionInsideActiveWard(__instance.transform.position, DeityType.Frey, 1))
            {
                float speedBonus = (ModConfig.FreyTier1CropGrowthSpeedBonusPercent?.Value ?? 50f) / 100f;
                __result *= (1.0 + speedBonus);
            }
        }
    }

    // ==========================================
    // 8. Food Duration (Frey L0 Consumption Slowdown & T2 Freeze)
    // ==========================================
    [HarmonyPatch(typeof(Player))]
    public static class PlayerFoodWardPatch
    {
        [HarmonyPatch("UpdateFood")]
        [HarmonyPrefix]
        public static void UpdateFood_Prefix(Player __instance, ref float dt, bool forceUpdate)
        {
            if (forceUpdate) return;

            // Frey Tier 2: Completely frozen food duration while standing inside active ward
            if ((ModConfig.FreyTier2FoodFreeze?.Value ?? true) &&
                WardConduitManager.IsPlayerInsideActiveWard(__instance, DeityType.Frey, 2))
            {
                dt = 0f;
                return;
            }

            // Frey Level 0: Significantly slowed food consumption rate (50% slower drain)
            if (WardConduitManager.IsPlayerInsideActiveWard(__instance, DeityType.Frey, 0))
            {
                float reduction = Mathf.Clamp01((ModConfig.FreyLevel0FoodDrainReductionPercent?.Value ?? 50f) / 100f);
                dt *= (1f - reduction);
            }
        }
    }

    // ==========================================
    // 9. CookingStation & Fermenter (Frey T3: Configurable Faster Processing)
    // ==========================================
    [HarmonyPatch(typeof(CookingStation))]
    public static class CookingStationWardPatch
    {
        [HarmonyPatch("GetDeltaTime")]
        [HarmonyPostfix]
        public static void GetDeltaTime_Postfix(CookingStation __instance, ref float __result)
        {
            if (__instance == null) return;
            if (WardConduitManager.IsPositionInsideActiveWard(__instance.transform.position, DeityType.Frey, 3))
            {
                float speedBonus = (ModConfig.FreyTier3CookingSpeedBonusPercent?.Value ?? 60f) / 100f;
                __result *= (1.0f + speedBonus);
            }
        }
    }

    [HarmonyPatch(typeof(Fermenter))]
    public static class FermenterWardPatch
    {
        [HarmonyPatch("GetFermentationTime")]
        [HarmonyPostfix]
        public static void GetFermentationTime_Postfix(Fermenter __instance, ref double __result)
        {
            if (__instance == null) return;
            if (WardConduitManager.IsPositionInsideActiveWard(__instance.transform.position, DeityType.Frey, 3))
            {
                float speedBonus = (ModConfig.FreyTier3CookingSpeedBonusPercent?.Value ?? 60f) / 100f;
                __result *= (1.0 + speedBonus);
            }
        }
    }

    // ==========================================
    // 10. Smelter / Windmill (Frey T4: Configurable Faster Windmills)
    // ==========================================
    [HarmonyPatch(typeof(Smelter))]
    public static class SmelterWardPatch
    {
        [HarmonyPatch("GetDeltaTime")]
        [HarmonyPostfix]
        public static void GetDeltaTime_Postfix(Smelter __instance, ref double __result)
        {
            if (__instance == null || __instance.m_windmill == null) return; // Only affect windmills
            if (WardConduitManager.IsPositionInsideActiveWard(__instance.transform.position, DeityType.Frey, 4))
            {
                float speedBonus = (ModConfig.FreyTier4WindmillSpeedBonusPercent?.Value ?? 100f) / 100f;
                __result *= (1.0 + speedBonus);
            }
        }
    }

    // ==========================================
    // 11. Skills XP (Odin T5: Configurable Skill XP Gain)
    // ==========================================
    [HarmonyPatch(typeof(Skills))]
    public static class SkillsWardPatch
    {
        [HarmonyPatch(nameof(Skills.RaiseSkill))]
        [HarmonyPrefix]
        public static void RaiseSkill_Prefix(Skills __instance, Skills.SkillType skillType, ref float factor)
        {
            var player = __instance.GetComponent<Player>();
            if (player != null)
            {
                if (WardConduitManager.IsPlayerInsideActiveWard(player, DeityType.Odin, 5))
                {
                    float xpBonus = (ModConfig.OdinTier5SkillXpBonusPercent?.Value ?? 30f) / 100f;
                    factor *= (1.0f + xpBonus);
                }
            }
        }
    }

    // ==========================================
    // 12. Procreation & Tameable (Freya T1 & T3)
    // ==========================================
    [HarmonyPatch(typeof(Procreation))]
    public static class ProcreationWardPatch
    {
        [HarmonyPatch("IsDue")]
        [HarmonyPostfix]
        public static void IsDue_Postfix(Procreation __instance, ref bool __result)
        {
            if (!__result && __instance != null)
            {
                // Freya Tier 1: Configurable faster procreation
                if (WardConduitManager.IsPositionInsideActiveWard(__instance.transform.position, DeityType.Freya, 1))
                {
                    var nview = __instance.GetComponent<ZNetView>();
                    if (nview != null && nview.IsValid())
                    {
                        long pregnantTicks = nview.GetZDO().GetLong(ZDOVars.s_pregnant, 0L);
                        if (pregnantTicks > 0)
                        {
                            var timeSpan = ZNet.instance.GetTime() - new DateTime(pregnantTicks);
                            float speedBonus = (ModConfig.FreyaTier1ProcreationSpeedBonusPercent?.Value ?? 60f) / 100f;
                            float threshold = __instance.m_pregnancyDuration / (1.0f + speedBonus);
                            if (timeSpan.TotalSeconds > threshold)
                            {
                                __result = true;
                            }
                        }
                    }
                }
            }
        }
    }

    [HarmonyPatch(typeof(Tameable))]
    public static class TameableWardPatch
    {
        private static readonly Action<Tameable, float> s_decreaseRemainingTime =
            AccessTools.MethodDelegate<Action<Tameable, float>>(AccessTools.Method(typeof(Tameable), "DecreaseRemainingTime"));

        private static readonly AccessTools.FieldRef<Tameable, ZNetView> s_nviewRef =
            AccessTools.FieldRefAccess<Tameable, ZNetView>("m_nview");

        private static readonly AccessTools.FieldRef<Tameable, MonsterAI> s_monsterAIRef =
            AccessTools.FieldRefAccess<Tameable, MonsterAI>("m_monsterAI");

        [HarmonyPatch("TamingUpdate")]
        [HarmonyPrefix]
        public static void TamingUpdate_Prefix(Tameable __instance)
        {
            if (__instance == null) return;
            var nview = s_nviewRef(__instance);
            if (nview == null || !nview.IsValid() || !nview.IsOwner()) return;

            // Freya Tier 3 (Soothing Caress): Accelerate taming on fed, untamed, unalerted beasts inside ward
            if (!__instance.IsTamed() && !__instance.IsHungry())
            {
                var monsterAI = s_monsterAIRef(__instance);
                if (monsterAI != null && !monsterAI.IsAlerted() &&
                    WardConduitManager.IsPositionInsideActiveWard(__instance.transform.position, DeityType.Freya, 3))
                {
                    float speedBonus = (ModConfig.FreyaTier3TamingSpeedBonusPercent?.Value ?? 80f) / 100f;
                    float extraSeconds = 3.0f * speedBonus;
                    if (extraSeconds > 0f)
                    {
                        s_decreaseRemainingTime(__instance, extraSeconds);
                    }
                }
            }
        }
    }

    // ==========================================
    // 13. Comfort Level (Freya T4: Configurable Comfort)
    // ==========================================
    [HarmonyPatch(typeof(SE_Rested))]
    public static class SERestedWardPatch
    {
        [HarmonyPatch(nameof(SE_Rested.CalculateComfortLevel), new Type[] { typeof(Player) })]
        [HarmonyPostfix]
        public static void CalculateComfortLevel_Postfix(Player player, ref int __result)
        {
            if (player != null && WardConduitManager.IsPlayerInsideActiveWard(player, DeityType.Freya, 4))
            {
                int bonus = ModConfig.FreyaTier4ComfortBonus?.Value ?? 3;
                __result += bonus;
            }
        }
    }

    // ==========================================
    // 14. Crafting & Repair Speed (Thor T4: Craftsman's Spark)
    // ==========================================
    [HarmonyPatch(typeof(InventoryGui))]
    public static class InventoryGuiWardPatch
    {
        [HarmonyPatch("UpdateRecipe")]
        [HarmonyPrefix]
        public static void UpdateRecipe_Prefix(Player player, ref float dt)
        {
            if (player != null && WardConduitManager.IsPlayerInsideActiveWard(player, DeityType.Thor, 4))
            {
                float speedBonus = (ModConfig.ThorTier4CraftingSpeedBonusPercent?.Value ?? 60f) / 100f;
                if (speedBonus > 0f)
                {
                    dt *= (1.0f + speedBonus);
                }
            }
        }
    }

    // ==========================================
    // 15. Domestic Sanctuary Access (Odin L0: Aegis of the Allfather)
    // ==========================================
    [HarmonyPatch(typeof(PrivateArea))]
    public static class PrivateAreaAccessPatch
    {
        private static readonly Action<PrivateArea, bool> s_flashShield =
            AccessTools.MethodDelegate<Action<PrivateArea, bool>>(AccessTools.Method(typeof(PrivateArea), "FlashShield"));

        [HarmonyPatch(nameof(PrivateArea.CheckAccess))]
        [HarmonyPostfix]
        public static void CheckAccess_Postfix(Vector3 point, float radius, bool flash, bool wardCheck, ref bool __result)
        {
            if (__result && (ModConfig.OdinLevel0PvPSanctuary?.Value ?? true) && Player.m_localPlayer != null)
            {
                foreach (var area in WardConduitManager.GetAllAreas())
                {
                    if (area == null || !WardConduitManager.IsAreaEnabled(area)) continue;
                    if (WardConduitManager.GetActiveGod(area) != DeityType.Odin) continue;

                    float r = WardConduitManager.CalculateRadius(area);
                    if (Vector3.Distance(point, area.transform.position) <= r + radius)
                    {
                        if (!WardConduitManager.IsPlayerPermitted(area, Player.m_localPlayer.GetPlayerID()))
                        {
                            if (flash)
                            {
                                s_flashShield(area, false);
                            }
                            __result = false;
                            return;
                        }
                    }
                }
            }
        }
    }
}
