using ReLogic.Content;
using Stellamod.Core.HealthbarSystem;
using Stellamod.Content.Areas.SpecialTiles.EffectTiles;
using Stellamod.Core.NPCHelpers;
using Stellamod.Core.TitleSystem;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Stellamod.Core.BossTracking;

namespace Stellamod.Core;

public enum BossLevel : byte
{
    Miniboss,
    Boss,
    Superboss
}


public class FightTimer
{
    public FightTimer(int npcToTrack)
    {
        whoAmI = npcToTrack;
    }
    public float timer;
    public int whoAmI;
}
public class BossFightTimer : ModSystem
{
    private List<FightTimer> _timers;
    public override void Load()
    {
        base.Load();
        _timers = new List<FightTimer>();
    }

    public override void PostUpdateEverything()
    {
        base.PostUpdateEverything();
        _timers.RemoveAll(x => x.whoAmI == -1);
        foreach (var timer in _timers)
        {
            timer.timer++;
            NPC npc = Main.npc[timer.whoAmI];
            if (!npc.active)
            {
                OutputTimer(timer.timer, npc.FullName, (float)npc.life / (float)npc.lifeMax);
                timer.whoAmI = -1;
            }
        }
    }

    public void StartTimer(int trackingNPC)
    {
        FightTimer timer = new FightTimer(trackingNPC);
        _timers.Add(timer);
    }

    public void OutputTimer(float timer, string displayName)
    {
        TimeSpan killTime = TimeSpan.FromSeconds(timer / 60f);
        string timeString = string.Format("{0:00}h:{1:00}m:{2:00}s", killTime.Hours, killTime.Minutes, killTime.Seconds);
        Main.NewText($"{displayName} - Fight Time: {timeString}", Color.SkyBlue);
    }
    public void OutputTimer(float timer, string displayName, float pct)
    {
        TimeSpan killTime = TimeSpan.FromSeconds(timer / 60f);
        string timeString = string.Format("{0:00}h:{1:00}m:{2:00}s", killTime.Hours, killTime.Minutes, killTime.Seconds);
        Main.NewText($"{displayName} {string.Format("{0:P2}.", pct)} - Fight Time: {timeString} ", Color.SkyBlue);
    }
}

public class ScarletBossGlobalNPC : GlobalNPC
{
    public override bool InstancePerEntity => true;
    public override bool AppliesToEntity(NPC entity, bool lateInstantiation)
    {
        return base.AppliesToEntity(entity, lateInstantiation) && entity.ModNPC is ScarletBoss;
    }
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
    }

    public override void SetDefaults(NPC entity)
    {
        base.SetDefaults(entity);
        NPCID.Sets.MPAllowedEnemies[entity.type] = true;
        entity.boss = true;

        /*
         *  Net Always makes sure the NPC will always exist for all clients
         *  Since by default npcs will not sync if too far from the player
         *  I wonder if we need this for our special town NPCs too
         */
        entity.netAlways = true;
    }
}

public abstract class ScarletBoss : ModNPC
{
    private Vector2 _arenaCenter;
    private bool _startTimer;
    private bool _hasShownNamePlate;
    public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
    {
        DifficultyChanges.ApplyDifficultyAndScaling(NPC, numPlayers);
    }

    public virtual bool AllowNameplateToBeShown()
    {
        return false;
    }

    public override void OnSpawn(IEntitySource source)
    {
        base.OnSpawn(source);

        foreach (var player in Main.ActivePlayers)
        {
            player.AddBuff(ModContent.BuffType<Flawless>(), 2);
        }
    }

    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        NPCSets.Heavy[Type] = true;
    }

    public override void SetDefaults()
    {
        base.SetDefaults();

    }

    public virtual BossLevel GetBossLevel()
    {
        return BossLevel.Boss;
    }

    public override void SendExtraAI(BinaryWriter writer)
    {

        base.SendExtraAI(writer);
        writer.WriteVector2(_arenaCenter);
    }

    public override void ReceiveExtraAI(BinaryReader reader)
    {
        base.ReceiveExtraAI(reader);
        _arenaCenter = reader.ReadVector2();
    }

    public Player MyTarget => Main.player[NPC.target];
    public float FacingDirectionToTarget => MyTarget.Center.X < NPC.Center.X ? -1 : 1;
    public int TargetDirection => (int)FacingDirectionToTarget;
    public IEntitySource SourceFromThis => NPC.GetSource_FromThis();
    public virtual Asset<Texture2D> BossIconTextureAsset
    {
        get
        {
            field ??= ModContent.Request<Texture2D>(base.Texture + "_BossIcon");
            return field;
        }
    }
    public virtual Asset<Texture2D> BossBarTextureAsset
    {
        get
        {
            field ??= ModContent.Request<Texture2D>(base.Texture + "_BossBar");
            return field;
        }
    }

    void UpdateHealthbar()
    {

    }
    public override bool? DrawHealthBar(byte hbPosition, ref float scale, ref Vector2 position)
    {
        if (!NPC.boss)
            return false;


        return false;
    }

    public override void AI()
    {
        base.AI();
        if (_arenaCenter == Vector2.Zero)
        {
            _arenaCenter = NPC.Center;
            NPC.netUpdate = true;
        }

        NPCSets.Heavy[Type] = true;
        BarrierBlockSystem.BossArenaCenter = _arenaCenter;
        if (Main.netMode == NetmodeID.Server)
            return;

        if (!NPC.boss)
            return;

        if(!_hasShownNamePlate && AllowNameplateToBeShown())
        {
            ShowNamePlate();
            _hasShownNamePlate = true;
        }
        if (!_startTimer)
        {
            ModContent.GetInstance<BossFightTimer>().StartTimer(NPC.whoAmI);
            _startTimer = true;
        }

        //Healthbar isn't going to appear instantly, so we can do funny things where the boss isn't a boss for a second

    }

    public override void OnKill()
    {
        base.OnKill();

    }


    public override bool CheckActive()
    {
        return false;
    }

    public virtual bool CanFight()
    {
        return true;
    }

    public void ShowNamePlate()
    {
        //UI can't run on the server
        if (Main.netMode == NetmodeID.Server)
            return;

        TitleCardUISystem uiSystem = ModContent.GetInstance<TitleCardUISystem>();
        uiSystem.OpenUI(DisplayName.Value, 7);
        uiSystem.titleUIState.titleCardUI.LineTexture = AssetReferences.Assets.Textures.UI.TitleCard.UnderlineBiome.Asset;
    }
}
