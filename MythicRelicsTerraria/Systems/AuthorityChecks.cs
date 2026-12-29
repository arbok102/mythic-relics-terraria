using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Xna.Framework;
using MythicRelicsTerraria.Common;
using MythicRelicsTerraria.Content;
using MythicRelicsTerraria.Content.Projectiles;
using MythicRelicsTerraria.Core;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Localization;
using Terraria.ModLoader.IO;

namespace MythicRelicsTerraria.Systems;

internal static class AuthorityChecks
{
    public static void Run(Action<bool, string> check, Mod mod)
    {
        int mode = Main.netMode, owner = Main.myPlayer; Player previous = Main.player[0]; bool moonLord = NPC.downedMoonlord;
        int targetSlot = Enumerable.Range(0, Main.maxNPCs).First(i => !Main.npc[i].active); NPC previousNpc = Main.npc[targetSlot];
        var originalProjectiles = new HashSet<int>(); foreach (Projectile p in Main.ActiveProjectiles) originalProjectiles.Add(p.whoAmI);
        var config = ModContent.GetInstance<RelicConfig>(); bool authoritiesEnabled = config.AuthoritiesEnabled;
        Main.netMode = NetmodeID.SinglePlayer; Main.myPlayer = 0;
        try
        {
            Player MakePlayer(RelicId relic)
            {
                var player = new Player { active = true, whoAmI = 0, statLifeMax = 400, statLifeMax2 = 400, statLife = 400,
                    statManaMax = 200, statManaMax2 = 200, statMana = 200, statDefense = new(), pickSpeed = 1, direction = 1 };
                player.Center = new Vector2(Main.spawnTileX * 16, Main.spawnTileY * 16);
                player.inventory[0] = new(ItemID.TerraBlade); player.selectedItem = 0;
                player.armor[3] = new(FusionRecipes.ItemType(relic)); player.GetModPlayer<RelicPlayer>().Equip(relic);
                player.GetModPlayer<RelicPlayer>().NetworkReady = true;
                Main.player[0] = player; return player;
            }
            void ClearProjectiles()
            { foreach (Projectile p in Main.ActiveProjectiles) if (!originalProjectiles.Contains(p.whoAmI)) p.Kill(); }
            var npc = new NPC(); npc.SetDefaults(NPCID.BlueSlime); npc.active = true; npc.whoAmI = targetSlot; npc.life = npc.lifeMax = 10000;
            Main.npc[targetSlot] = npc;
            foreach (var fusion in FusionCatalog.All)
            {
                Player player = MakePlayer(fusion.Id); npc.Center = player.Center + new Vector2(220, 0); npc.life = npc.lifeMax;
                var relics = player.GetModPlayer<RelicPlayer>(); var state = player.GetModPlayer<ExpandedRelicPlayer>();
                var powers = player.GetModPlayer<AuthorityPlayer>(); state.TargetIndex = targetSlot; state.CombatTicks = 300; state.SoulCharges = 4;
                relics.PostUpdateEquips(); relics.PostUpdateRunSpeeds();
                foreach (RelicId component in fusion.Components)
                {
                    check(EffectCatalog.ByRelic[component].All(relics.Enabled), "fusion_inherits_" + fusion.Id + "_" + component);
                    check(RelicInteractionSystem.Owns(player, component), "fusion_grants_component_access_" + fusion.Id + "_" + component);
                }
                var before = relics.Equipped.Mask; foreach (RelicId component in fusion.Components) relics.Equip(component);
                check(relics.Equipped.Mask == before && state.Rules.Select(r => r.Id).Distinct().Count() == state.Rules.Count, "fusion_component_dedup_" + fusion.Id);
                var ownRule = AuthorityPlayer.Rule(fusion.Id);
                if (fusion.Id == RelicId.ArsenalAuthority)
                { var vault = RelicWorkbenchSystem.Instance.For(player); vault.Items[0] = new(ItemID.WoodenSword); vault.Items[37] = new(ItemID.TerraBlade); }
                if (fusion.Id == RelicId.CelestialAuthority) player.velocity.Y = -2;
                powers.UpdatePowers();
                if (fusion.Id is RelicId.WarAuthority or RelicId.IllusionAuthority or RelicId.DestructionAuthority)
                    for (int i = 0; i < 6; i++) powers.OnOrdinaryHit(npc, new NPC.HitInfo(), 30);
                if (fusion.Id is RelicId.TempestAuthority or RelicId.OceanAuthority or RelicId.SolarAuthority or RelicId.LunarAuthority or RelicId.DeathAuthority or
                    RelicId.WarAuthority or RelicId.NatureAuthority or RelicId.MagicAuthority or RelicId.CelestialAuthority or RelicId.IllusionAuthority or RelicId.LifeAuthority or
                    RelicId.DestructionAuthority or RelicId.ArsenalAuthority or RelicId.KnowledgeAuthority)
                    check(state.Timers[ownRule.Id] > 0, "authority_synergy_triggered_" + fusion.Id);
                foreach (Projectile p in Main.ActiveProjectiles)
                    if (!originalProjectiles.Contains(p.whoAmI))
                    {
                        if (p.ModProjectile is DivineStrike strike) { strike.AI(); check(p.active && p.damage > 0 && CatalogCombat.Generated(p), "authority_strike_active_and_guarded_" + fusion.Id); }
                        if (p.ModProjectile is AuthoritySigil sigil) { sigil.AI(); check(p.active && !p.friendly, "authority_sigil_visual_only_" + fusion.Id); }
                    }
                int attackCount = 0; foreach (Projectile p in Main.ActiveProjectiles) if (p.owner == 0 && p.friendly && CatalogCombat.Generated(p)) attackCount++;
                check(attackCount <= 48, "authority_projectile_cap_" + fusion.Id);
                var recipe = Main.recipe.Take(Recipe.numRecipes).Single(r => r.createItem.type == FusionRecipes.ItemType(fusion.Id));
                check(fusion.Components.All(id => recipe.requiredItem.Any(item => item.type == FusionRecipes.ItemType(id) && item.stack == 1)) &&
                    recipe.requiredItem.Any(item => item.type == FusionRecipes.ItemType(RelicId.DivineSpark)) && recipe.requiredItem.Any(item => item.type == ItemID.LunarBar && item.stack == 10), "authority_recipe_ingredients_" + fusion.Id);
                check(recipe.DecraftDisabled, "authority_cannot_refund_catalyst_through_shimmer_" + fusion.Id);
                int sparkAmount = 1; RecipeLoader.ConsumeIngredient(recipe, FusionRecipes.ItemType(RelicId.DivineSpark), ref sparkAmount, false);
                int componentAmount = 1; RecipeLoader.ConsumeIngredient(recipe, FusionRecipes.ItemType(fusion.Components[0]), ref componentAmount, false);
                check(sparkAmount == 0 && componentAmount == 1, "authority_recipe_reusable_catalyst_only_" + fusion.Id);
                var ingredients = fusion.Components.Select(id => new Item(FusionRecipes.ItemType(id))).ToList(); ingredients[0].GetGlobalItem<MythicInscription>().Level = 7;
                Item unconsumedCatalyst = new(FusionRecipes.ItemType(RelicId.DivineSpark)); unconsumedCatalyst.GetGlobalItem<MythicInscription>().Level = 10; ingredients.Add(unconsumedCatalyst);
                Item output = new(FusionRecipes.ItemType(fusion.Id)); RecipeLoader.OnCraft(output, recipe, ingredients, new Item());
                check(output.GetGlobalItem<MythicInscription>().Level == 7, "fusion_preserves_component_inscription_not_catalyst_" + fusion.Id);
                ClearProjectiles();
            }
            Player disabled = MakePlayer(RelicId.ImmortalityAuthority); var disabledRelics = disabled.GetModPlayer<RelicPlayer>();
            config.AuthoritiesEnabled = false;
            check(!disabledRelics.Enabled(EffectId.GiantLife) && !RelicInteractionSystem.Owns(disabled, RelicId.GiantHeart), "disabled_fusion_cannot_leak_inherited_effects_or_access");
            disabledRelics.Equip(RelicId.GiantHeart);
            check(disabledRelics.Enabled(EffectId.GiantLife), "direct_component_survives_disabled_fusion");
            config.AuthoritiesEnabled = authoritiesEnabled;

            Player catalyst = MakePlayer(RelicId.DivineSpark); Item spark = new(FusionRecipes.ItemType(RelicId.DivineSpark)); catalyst.inventory[1] = spark;
            var sparkData = spark.GetGlobalItem<DivineSparkProgress>(); sparkData.Stage = 6;
            check(!FusionRecipes.HasCatalyst(catalyst), "spark_stage_six_cannot_fuse"); sparkData.Stage = 7;
            check(FusionRecipes.HasCatalyst(catalyst), "spark_stage_seven_can_fuse");
            var gatedRecipe = Main.recipe.Take(Recipe.numRecipes).Single(r => r.createItem.type == FusionRecipes.ItemType(RelicId.TempestAuthority));
            NPC.downedMoonlord = false; check(!RecipeLoader.RecipeAvailable(gatedRecipe), "authority_recipe_requires_moon_lord_world");
            NPC.downedMoonlord = true; sparkData.Stage = 6; check(!RecipeLoader.RecipeAvailable(gatedRecipe), "authority_recipe_requires_ascended_catalyst");
            sparkData.Stage = 7; check(RecipeLoader.RecipeAvailable(gatedRecipe), "authority_recipe_unlocked_by_world_and_catalyst");
            NPC.downedMoonlord = moonLord;
            Item saved = ItemIO.Load(ItemIO.Save(spark)); Item cloned = spark.Clone();
            check(saved.GetGlobalItem<DivineSparkProgress>().Stage == 7 && cloned.GetGlobalItem<DivineSparkProgress>().Stage == 7, "spark_stage_itemio_and_clone");
            cloned.GetGlobalItem<DivineSparkProgress>().Stage = 1;
            check(sparkData.Stage == 7, "spark_clone_has_independent_stage");
            using (var stream = new MemoryStream())
            { sparkData.NetSend(spark, new BinaryWriter(stream)); stream.Position = 0; var incoming = saved.GetGlobalItem<DivineSparkProgress>(); incoming.Stage = 0; incoming.NetReceive(saved, new BinaryReader(stream)); check(incoming.Stage == 7, "spark_stage_network_roundtrip"); }
            sparkData.LoadData(spark, new TagCompound { ["stage"] = 255 }); check(sparkData.Stage == 7, "spark_stage_invalid_save_clamped");
            sparkData.UpdateAccessory(spark, catalyst, false); catalyst.GetModPlayer<RelicPlayer>().PostUpdateEquips();
            check(catalyst.statLifeMax2 == 445 && catalyst.statManaMax2 == 245 && catalyst.statDefense == 7, "spark_stage_seven_equipped_benefits");
            check(Main.ItemDropsDB.GetRulesForNPCID(NPCID.KingSlime, false).OfType<CommonDrop>().Any(drop => drop.itemId == spark.type) &&
                Main.ItemDropsDB.GetRulesForNPCID(NPCID.EyeofCthulhu, false).OfType<CommonDrop>().Any(drop => drop.itemId == spark.type), "spark_early_boss_loot_registered");

            Player arsenal = MakePlayer(RelicId.ArsenalAuthority); var record = RelicWorkbenchSystem.Instance.For(arsenal);
            record.Items[37] = new(ItemID.TerraBlade); record.Items[37].GetGlobalItem<MythicInscription>().Level = 5;
            record.Legion[7] = NPCID.CaveBat; record.LegionNames[7] = RelicCreatureRegistry.Key(NPCID.CaveBat);
            var loaded = RelicWorkbenchSystem.LoadVault(RelicWorkbenchSystem.SaveVault(record));
            check(loaded.Items.Length == 40 && loaded.Items[37].GetGlobalItem<MythicInscription>().Level == 5 && loaded.Legion.Length == 8 && loaded.Legion[7] == NPCID.CaveBat, "expanded_vault_and_legion_roundtrip");
            check(RelicWorkbenchSystem.StorageCapacity(arsenal, RelicWorkbench.Arsenal) == 40 && arsenal.GetModPlayer<AuthorityPlayer>().CombatArsenalSlots == 40, "arsenal_authority_capacity_40");
            arsenal.GetModPlayer<RelicPlayer>().ResetEffects(); arsenal.armor[3] = new(FusionRecipes.ItemType(RelicId.GilgameshBelt)); arsenal.GetModPlayer<RelicPlayer>().Equip(RelicId.GilgameshBelt);
            check(RelicWorkbenchSystem.StorageCapacity(arsenal, RelicWorkbench.Arsenal) == 20 && RelicWorkbenchSystem.VisibleStorageSlots(arsenal, RelicWorkbench.Arsenal) >= 38 && !record.Items[37].IsAir, "base_arsenal_retains_and_exposes_overflow_for_withdrawal");

            Player eternal = MakePlayer(RelicId.EternityAuthority); eternal.statLife = 0;
            var eternalState = eternal.GetModPlayer<ExpandedRelicPlayer>(); var eternalPowers = eternal.GetModPlayer<AuthorityPlayer>();
            bool sound = true, dust = true; var reason = PlayerDeathReason.ByCustomReason(NetworkText.FromLiteral("Authority regression"));
            check(!eternalPowers.PreKill(500, 0, false, ref sound, ref dust, ref reason) && eternal.statLife == 100, "eternity_authority_rescue");
            check(!eternal.GetModPlayer<RelicSurvivalPlayer>().PreKill(500, 0, false, ref sound, ref dust, ref reason) && eternal.GetModPlayer<RelicSurvivalPlayer>().State.PhoenixTicks == 0, "eternity_and_phoenix_no_double_rescue_cost");
            eternalState.LastRescueTick = ulong.MaxValue;
            check(eternalPowers.PreKill(500, 0, false, ref sound, ref dust, ref reason) && eternalState.Timers[EffectId.EternityAuthority_AuthoritySynergy] == 18000, "eternity_cooldown_cannot_repeat");

            Player immortal = MakePlayer(RelicId.ImmortalityAuthority); immortal.statLife = 80;
            var immortalState = immortal.GetModPlayer<ExpandedRelicPlayer>(); var survival = immortal.GetModPlayer<RelicSurvivalPlayer>();
            var hurt = new Player.HurtModifiers(); immortalState.ModifyHurt(ref hurt); survival.ModifyHurt(ref hurt);
            var hit = hurt.ToHurtInfo(400, 0, 0, 0, true);
            check(immortal.GetModPlayer<AuthorityPlayer>().ConsumableDodge(hit), "immortality_heavy_hit_block");
            check(!survival.ConsumableDodge(hit) && !immortalState.ConsumableDodge(hit) && survival.State.GiantTicks == 0 && immortalState.Timers[EffectId.ImmortalityAuthority_AuthoritySynergy] == 900, "coordinated_protections_do_not_double_spend");
            ClearProjectiles();
        }
        finally
        {
            foreach (Projectile p in Main.ActiveProjectiles) if (!originalProjectiles.Contains(p.whoAmI)) p.Kill();
            Main.player[0] = previous; Main.npc[targetSlot] = previousNpc; Main.netMode = mode; Main.myPlayer = owner; config.AuthoritiesEnabled = authoritiesEnabled; NPC.downedMoonlord = moonLord;
        }
    }
}
