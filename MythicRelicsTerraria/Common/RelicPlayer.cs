using System;
using System.Linq;
using MythicRelicsTerraria.Core;
using MythicRelicsTerraria.Systems;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace MythicRelicsTerraria.Common;

public sealed class RelicPlayer : ModPlayer
{
    public EquippedEffects Equipped { get; private set; } = new();
    public EffectPreferences Preferences { get; private set; } = new();
    public Guid Identity { get; private set; } = Guid.NewGuid();
    public bool ShowVisuals = true, ShowParticles = true, PlaySounds = true;
    public bool NetworkReady { get; internal set; }
    public int SentSequence { get; internal set; }
    public int ReceivedSequence { get; internal set; }

    public override void Initialize()
    {
        // ModPlayer instances are cloned from a template: never share mutable reference fields.
        Equipped = new(); Preferences = new(); Identity = Guid.NewGuid();
        ShowVisuals = ShowParticles = PlaySounds = true;
        NetworkReady = false; SentSequence = ReceivedSequence = 0;
    }

    public void Equip(RelicId relic)
    {
        Equipped.Equip(relic);
        foreach (RelicId source in FusionCatalog.SourcesFor(relic)) Player.GetModPlayer<ExpandedRelicPlayer>().Register(source);
    }
    public bool Enabled(EffectId effect)
    {
        var config = ModContent.GetInstance<RelicConfig>();
        if (!Equipped.Has(effect) || !Preferences.IsEnabled(effect) || !config.Allows(EffectCatalog.Get(effect))) return false;
        var origins = Equipped.Origins(effect);
        if ((origins & EffectCatalog.SourceFlag(EffectCatalog.Get(effect).Relic)) != 0) return true;
        foreach (var fusion in FusionCatalog.All)
            if ((origins & EffectCatalog.SourceFlag(fusion.Id)) != 0 && config.AllowsRelic(fusion.Id)) return true;
        return false;
    }
    public override void ResetEffects() => Equipped.Reset();
    public override void UpdateDead() => Equipped.Reset();
    public override void PostUpdateEquips()
    {
        Player.GetModPlayer<ExpandedRelicPlayer>().ApplyTraining();
        PassiveStats.Apply(Player, this); Player.GetModPlayer<ExpandedRelicPlayer>().ApplyEquipment();
        Player.GetModPlayer<AuthorityPlayer>().ApplyEquipment();
    }
    public override void PostUpdateRunSpeeds()
    {
        PassiveStats.ApplyMovement(Player, this); Player.GetModPlayer<ExpandedRelicPlayer>().ApplyMovement();
        Player.GetModPlayer<AuthorityPlayer>().ApplyMovement();
    }

    public override void SaveData(TagCompound tag)
    {
        tag["dataVersion"] = 1;
        tag["characterId"] = Identity.ToString("D");
        tag["disabledEffects"] = Preferences.Disabled.ToList();
        tag["showVisuals"] = ShowVisuals;
        tag["showParticles"] = ShowParticles;
        tag["playSounds"] = PlaySounds;
    }
    public override void LoadData(TagCompound tag)
    {
        if (Guid.TryParse(tag.GetString("characterId"), out var identity) && identity != Guid.Empty) Identity = identity;
        Preferences.Load(tag.GetList<string>("disabledEffects"));
        ShowVisuals = !tag.ContainsKey("showVisuals") || tag.GetBool("showVisuals");
        ShowParticles = !tag.ContainsKey("showParticles") || tag.GetBool("showParticles");
        PlaySounds = !tag.ContainsKey("playSounds") || tag.GetBool("playSounds");
    }
    public override void OnEnterWorld()
    {
        NetworkReady = Main.netMode != NetmodeID.MultiplayerClient;
        SentSequence = ReceivedSequence = 0;
        if (Main.netMode == NetmodeID.MultiplayerClient) RelicNetwork.SendHello(Player);
        else RelicWorkbenchSystem.Instance.BindCaptures(Player);
    }
    public override void SyncPlayer(int toWho, int fromWho, bool newPlayer)
    {
        if (Main.netMode == NetmodeID.MultiplayerClient && Player.whoAmI == Main.myPlayer)
            RelicNetwork.SendHello(Player);
        else if (Main.netMode == NetmodeID.Server && NetworkReady)
            RelicNetwork.SendSnapshot(Player, toWho, fromWho);
    }
    public override void CopyClientState(ModPlayer targetCopy)
    {
        var copy = (RelicPlayer)targetCopy;
        if (ReferenceEquals(copy.Preferences, Preferences)) copy.Preferences = new();
        copy.Preferences.DisabledMask = Preferences.DisabledMask;
    }
    public override void SendClientChanges(ModPlayer clientPlayer)
    {
        if (Preferences.DisabledMask != ((RelicPlayer)clientPlayer).Preferences.DisabledMask)
            RelicNetwork.SendPreferences(Player);
    }
    public override void PlayerDisconnect()
    {
        if (Main.netMode == NetmodeID.Server && NetworkReady)
            {ModContent.GetInstance<RelicWorldSystem>().Capture(Player);RelicTrainingLedger.Capture(Player);}
        NetworkReady = false;
    }
    internal void BindIdentity(Guid identity) => Identity = identity;
}
