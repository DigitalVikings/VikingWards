using System.Collections.Generic;
using VikingWards.Configuration;

namespace VikingWards.Conduits
{
    public static class WardRiteRegistry
    {
        private static readonly Dictionary<string, WardRiteDefinition> _byId = new();
        private static readonly Dictionary<DeityType, List<WardRiteDefinition>> _byDeity = new();

        static WardRiteRegistry()
        {
            RegisterOdin();
            RegisterThor();
            RegisterFrey();
            RegisterTyr();
            RegisterFreya();
        }

        private static void Register(WardRiteDefinition def)
        {
            _byId[def.Id] = def;
            if (!_byDeity.TryGetValue(def.Deity, out var list))
            {
                list = new List<WardRiteDefinition>();
                _byDeity[def.Deity] = list;
            }
            list.Add(def);
        }

        public static WardRiteDefinition? GetById(string id)
        {
            _byId.TryGetValue(id, out var def);
            return def;
        }

        public static IReadOnlyList<WardRiteDefinition> GetForDeity(DeityType deity)
        {
            if (_byDeity.TryGetValue(deity, out var list))
            {
                return list;
            }
            return System.Array.Empty<WardRiteDefinition>();
        }

        private static void RegisterOdin()
        {
            Register(new WardRiteDefinition(
                "odin_1_sanctuary", DeityType.Odin, 1,
                "Mimir's Well", "ᚩ",
                () => $"Permitted players gain +{ModConfig.OdinTier1StaminaRegenPercent.Value:F0}% Stamina Regeneration and +{ModConfig.OdinTier1EitrRegenPercent.Value:F0}% Eitr Regeneration inside the ward.",
                new OfferingCost("GreydwarfEye", 5),
                new OfferingCost("Feathers", 5),
                new OfferingCost("Ruby", 1)));

            Register(new WardRiteDefinition(
                "odin_2_shroud", DeityType.Odin, 2,
                "Raven's Shroud", "ᚱ",
                () => $"Reduces wild roaming creature detection range by {ModConfig.OdinTier2DetectionReductionPercent.Value:F0}% outside the perimeter.",
                new OfferingCost("Guck", 4),
                new OfferingCost("BoneFragments", 8),
                new OfferingCost("Feathers", 4)));

            Register(new WardRiteDefinition(
                "odin_3_featherfall", DeityType.Odin, 3,
                "Rune of Unyielding Stone", "ᛋ",
                () => $"Eliminates {ModConfig.OdinTier3FallDamageReductionPercent.Value:F0}% of fall damage within the ward boundary.",
                new OfferingCost("FreezeGland", 4),
                new OfferingCost("Obsidian", 8),
                new OfferingCost("WolfFang", 4)));

            Register(new WardRiteDefinition(
                "odin_4_silent_horizon", DeityType.Odin, 4,
                "Silent Horizon", "ᚼ",
                () => $"Reduces the frequency of base raid rolls targeting this settlement by {ModConfig.OdinTier4RaidReductionPercent.Value:F0}%.",
                new OfferingCost("GoblinTotem", 1),
                new OfferingCost("Needle", 5),
                new OfferingCost("Tar", 8)));

            Register(new WardRiteDefinition(
                "odin_5_thought_memory", DeityType.Odin, 5,
                "Thought & Memory", "ᛗ",
                () => $"Permitted players gain +{ModConfig.OdinTier5SkillXpBonusPercent.Value:F0}% increased skill XP gain on all actions performed inside the ward boundary.",
                new OfferingCost("Eitr", 5),
                new OfferingCost("BlackMarble", 10),
                new OfferingCost("Sap", 5)));
        }

        private static void RegisterThor()
        {
            Register(new WardRiteDefinition(
                "thor_1_armor", DeityType.Thor, 1,
                "Sparks of Bilskirnir", "ᚦ",
                () => $"Structural pieces gain +{ModConfig.ThorTier1PieceArmor.Value:F0} flat piece armor against all damage types.",
                new OfferingCost("Copper", 5),
                new OfferingCost("Tin", 5),
                new OfferingCost("SurtlingCore", 2)));

            Register(new WardRiteDefinition(
                "thor_2_stride", DeityType.Thor, 2,
                "Charged Stride", "ᛏ",
                () => $"Permitted players gain +{ModConfig.ThorTier2MoveSpeedBonusPercent.Value:F0}% movement and sprint speed inside the barrier.",
                new OfferingCost("Iron", 6),
                new OfferingCost("SurtlingCore", 2),
                new OfferingCost("Ooze", 5)));

            Register(new WardRiteDefinition(
                "thor_3_weather", DeityType.Thor, 3,
                "Stormcaller's Aegis", "ᛊ",
                "Immunity to adverse weather debuffs (Freezing, Cold, Wet) inside the sphere. Fires never extinguish from rain.",
                new OfferingCost("Silver", 6),
                new OfferingCost("FreezeGland", 4),
                new OfferingCost("Crystal", 1)));

            Register(new WardRiteDefinition(
                "thor_4_craftspeed", DeityType.Thor, 4,
                "Craftsman's Spark", "ᛈ",
                () => $"Crafting and station production are accelerated by {ModConfig.ThorTier4CraftingSpeedBonusPercent.Value:F0}%.",
                new OfferingCost("BlackMetal", 8),
                new OfferingCost("LinenThread", 5),
                new OfferingCost("SurtlingCore", 3)));

            Register(new WardRiteDefinition(
                "thor_5_rebate", DeityType.Thor, 5,
                "Forge of Thrudvang", "ᚹ",
                () => $"Crafting weapons, armor, and base structures grants a {ModConfig.ThorTier5CraftingRefundPercent.Value:F0}% chance to duplicate/refund materials.",
                new OfferingCost("FlametalNew", 6),
                new OfferingCost("Softtissue", 5),
                new OfferingCost("WoodAsh", 5)));
        }

        private static void RegisterFrey()
        {
            Register(new WardRiteDefinition(
                "frey_1_crops", DeityType.Frey, 1,
                "Sun of the Vanir", "ᚠ",
                () => $"Crops, flora, and trees planted within the ward grow {ModConfig.FreyTier1CropGrowthSpeedBonusPercent.Value:F0}% faster.",
                new OfferingCost("AncientSeed", 3),
                new OfferingCost("CarrotSeeds", 5),
                new OfferingCost("Honey", 8)));

            Register(new WardRiteDefinition(
                "frey_2_food_freeze", DeityType.Frey, 2,
                "Preserving Cellar", "ᛃ",
                "Active food buff decay timers are frozen on permitted players while resting or standing within the ward sphere.",
                new OfferingCost("TurnipSeeds", 5),
                new OfferingCost("Entrails", 8),
                new OfferingCost("Bloodbag", 5)));

            Register(new WardRiteDefinition(
                "frey_3_cooking_speed", DeityType.Frey, 3,
                "Ever-Warm Hearth", "ᚲ",
                () => $"Cauldrons, fermenters, and cooking ovens process foods, meads, and potions {ModConfig.FreyTier3CookingSpeedBonusPercent.Value:F0}% faster.",
                new OfferingCost("OnionSeeds", 5),
                new OfferingCost("Sausages", 5),
                new OfferingCost("WolfMeat", 5)));

            Register(new WardRiteDefinition(
                "frey_4_mill_speed", DeityType.Frey, 4,
                "Bountiful Grain", "ᛒ",
                () => $"Windmills and grain processing operate at +{ModConfig.FreyTier4WindmillSpeedBonusPercent.Value:F0}% accelerated speed.",
                new OfferingCost("Barley", 15),
                new OfferingCost("Cloudberry", 10),
                new OfferingCost("LoxMeat", 5)));

            Register(new WardRiteDefinition(
                "frey_5_harvest_yield", DeityType.Frey, 5,
                "Feast of Skírnir", "ᛜ",
                () => $"Gathering and harvesting plants and crops yields +{ModConfig.FreyTier5ForagingYieldBonusPercent.Value:F0}% bonus produce.",
                new OfferingCost("MushroomMagecap", 8),
                new OfferingCost("MushroomJotunPuffs", 8),
                new OfferingCost("RoyalJelly", 4)));
        }

        private static void RegisterTyr()
        {
            Register(new WardRiteDefinition(
                "tyr_1_damage", DeityType.Tyr, 1,
                "Vanguard Stance", "ᛏ",
                () => $"Permitted defenders deal +{ModConfig.TyrTier1DamageBonusPercent.Value:F0}% increased physical damage against all targets while inside the ward boundary.",
                new OfferingCost("Bronze", 5),
                new OfferingCost("BoneFragments", 5),
                new OfferingCost("TrollHide", 3)));

            Register(new WardRiteDefinition(
                "tyr_2_armor", DeityType.Tyr, 2,
                "Shieldwall Rite", "ᛉ",
                () => $"Permitted defenders gain +{ModConfig.TyrTier2BodyArmor.Value:F0} flat body armor while inside the ward boundary.",
                new OfferingCost("Iron", 6),
                new OfferingCost("Chain", 2),
                new OfferingCost("Root", 3)));

            Register(new WardRiteDefinition(
                "tyr_3_stamina", DeityType.Tyr, 3,
                "Unyielding Endurance", "ᚢ",
                () => $"Weapon attack stamina efficiency is increased by +{ModConfig.TyrTier3AttackStaminaEfficiencyPercent.Value:F0}% for all permitted players.",
                new OfferingCost("Silver", 6),
                new OfferingCost("WolfFang", 6),
                new OfferingCost("WolfClaw", 2)));

            Register(new WardRiteDefinition(
                "tyr_4_kill_restore", DeityType.Tyr, 4,
                "Tyr's Judgment", "ᛞ",
                () => $"Slaying an enemy inside the perimeter restores +{ModConfig.TyrTier4HealthOnKill.Value:F0} Health and +{ModConfig.TyrTier4StaminaOnKill.Value:F0} Stamina to the killer.",
                new OfferingCost("BlackMetal", 8),
                new OfferingCost("Needle", 6),
                new OfferingCost("TrophyGoblin", 2)));

            Register(new WardRiteDefinition(
                "tyr_5_slow_field", DeityType.Tyr, 5,
                "Biting Fetters", "ᚾ",
                () => $"Hostile creatures entering the ward boundary suffer a continuous {ModConfig.TyrTier5EnemySlowPercent.Value:F0}% movement speed slow debuff.",
                new OfferingCost("Carapace", 8),
                new OfferingCost("Mandible", 4),
                new OfferingCost("Sinew", 3)));
        }

        private static void RegisterFreya()
        {
            Register(new WardRiteDefinition(
                "freya_1_procreation", DeityType.Freya, 1,
                "Mother of Beasts", "ᛖ",
                () => $"Tamed animals (boars, wolves, lox, asksvin) mate and procreate {ModConfig.FreyaTier1ProcreationSpeedBonusPercent.Value:F0}% faster within the ward.",
                new OfferingCost("Dandelion", 10),
                new OfferingCost("Raspberry", 10),
                new OfferingCost("TrophyDeer", 2)));

            Register(new WardRiteDefinition(
                "freya_2_health_regen", DeityType.Freya, 2,
                "Sylvan Shelter", "ᛚ",
                () => $"Permitted players gain +{ModConfig.FreyaTier2HealthRegenPercent.Value:F0}% health regeneration rate inside the perimeter.",
                new OfferingCost("ElderBark", 8),
                new OfferingCost("Guck", 4),
                new OfferingCost("Thistle", 6)));

            Register(new WardRiteDefinition(
                "freya_3_taming_speed", DeityType.Freya, 3,
                "Soothing Caress", "ᛈ",
                () => $"Acclimating and taming wild beasts progresses {ModConfig.FreyaTier3TamingSpeedBonusPercent.Value:F0}% faster.",
                new OfferingCost("FreezeGland", 5),
                new OfferingCost("WolfPelt", 5),
                new OfferingCost("Cloudberry", 5)));

            Register(new WardRiteDefinition(
                "freya_4_comfort", DeityType.Freya, 4,
                "Cat-Drawn Carriage", "ᛟ",
                () => $"Base Comfort level is increased by +{ModConfig.FreyaTier4ComfortBonus.Value} within the ward sphere (+{ModConfig.FreyaTier4ComfortBonus.Value} min Rested duration).",
                new OfferingCost("Tar", 8),
                new OfferingCost("LoxPelt", 4),
                new OfferingCost("Flax", 8)));

            Register(new WardRiteDefinition(
                "freya_5_tool_stamina", DeityType.Freya, 5,
                "Sanctuary of Fólkvangr", "ᛝ",
                () => $"Tool stamina efficiency (hammer, hoe, cultivator, axes, pickaxes) is increased by +{ModConfig.FreyaTier5ToolStaminaEfficiencyPercent.Value:F0}% within the perimeter.",
                new OfferingCost("Softtissue", 6),
                new OfferingCost("Sap", 6),
                new OfferingCost("AsksvinHide", 3)));
        }
    }
}
