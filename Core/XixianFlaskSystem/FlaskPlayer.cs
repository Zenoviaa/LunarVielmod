using Stellamod.Core.ArmorRework;
using Stellamod.Core.ClassReworkSystem;
using Stellamod.Items.Insources;
using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;


namespace Stellamod.Core.XixianFlaskSystem;

public static class FlaskExtensions
{
    extension(Player player)
    {
        private FlaskPlayer FlaskPlayer => player.GetModPlayer<FlaskPlayer>();
        public int MaxInsourceCount
        {
            get => player.FlaskPlayer.maxInsourceCount;
            set => player.FlaskPlayer.maxInsourceCount = value;
        }

        public int InsourceTime
        {
            get => player.FlaskPlayer.insourceTime;
            set => player.FlaskPlayer.insourceTime = value;
        }

        public bool HasUnlockedFlask
        {
            get => player.FlaskPlayer.unlockedFlask;
            set => player.FlaskPlayer.unlockedFlask = value;

        }
        public bool HasOpenedFlaskAtleastOnce
        {
            get => player.FlaskPlayer.openedFlask;
            set => player.FlaskPlayer.openedFlask = value;

        }

        public float InsourceSecondsBonusPerInsource
        {
            get => player.FlaskPlayer.insourceSecondsBonusPerInsource;
            set => player.FlaskPlayer.insourceSecondsBonusPerInsource = value;

        }
    }
}
public class FlaskPlayer : ModPlayer
{
    float _echoTimer;
    private List<Item> _insources = new List<Item>();
    private List<Item> _unlockedInsources = new List<Item>();
    private List<int> _itemTypes = new List<int>();

    public int maxInsourceCount;
    public int insourceTime;
    public bool unlockedFlask;
    public bool openedFlask;
    public float insourceSecondsBonusPerInsource;
    public int honeyStacks;
    public int barbedWireStacks;
    public int berserkingStacks;
    public int echoStacks;
    public Dictionary<int, int> Stacks = new Dictionary<int, int>();
    public static event Action<Player> OnProc;
    public override void ResetEffects()
    {
        base.ResetEffects();
        maxInsourceCount = 1;
        insourceTime = 0;
        insourceSecondsBonusPerInsource = 0;


        if(honeyStacks > 0)
        {
            Player.AddBuff(BuffID.Honey, 60 * 10 * honeyStacks);
            honeyStacks = 0;
        }

        if(barbedWireStacks > 0)
        {
            Player.AddBuff(ModContent.BuffType<BarbedWireInsourceBuff>(), 60 * 10 * barbedWireStacks);
            barbedWireStacks = 0;
        }
        if(berserkingStacks > 0)
        {
            Player.AddBuff(ModContent.BuffType<BerserkingInsourceBuff>(), 300 * berserkingStacks);
            berserkingStacks = 0;
        }
        if(echoStacks > 0)
        {
            _echoTimer--;
            if(_echoTimer <= 0)
            {
                _echoTimer = 24;
                echoStacks--;
                if (Player.whoAmI == Main.myPlayer)
                {
                    Projectile.NewProjectile(Player.GetSource_FromThis(), Player.Center + MRand.NextVector2Circular(32, 32), Vector2.Zero,
                        ModContent.ProjectileType<EchoBoom>(), Player.GetModPlayer<ClassReworkPlayer>().ScalingWeaponDamage() * 2, 1, Player.whoAmI);
                }
            }

        }
        if(echoStacks <= 0)
        {
            _echoTimer = 0;
        }
        //Player.ClearBuff(ModContent.BuffType<CannotUseFlask>());
       // Player.ClearBuff(BuffID.PotionSickness);
    }

    /// <summary>
    /// Adds a stack of the insource to the active ones
    /// </summary>
    /// <param name="insourceType"></param>
    private void AddStack(int insourceType)
    {
        if (!Stacks.ContainsKey(insourceType))
            Stacks.Add(insourceType, 1);
        else
        {
            Stacks[insourceType]++;
        }
    }

    /// <summary>
    /// Clear stacks
    /// </summary>
    /// <param name="insourceType"></param>
    public void ClearStacks(int insourceType)
    {
        if (Stacks.ContainsKey(insourceType))
        {
            Stacks[insourceType] = 0;
        }
    }

    public bool HasActiveStacks(int insourceType) => Stacks.ContainsKey(insourceType) && Stacks[insourceType] > 0;


    public override void PostUpdateMiscEffects()
    {
        base.PostUpdateMiscEffects();
        if (Main.myPlayer == Player.whoAmI && LunarVeilKeybinds.FlaskKeybind.JustPressed)
        {
            if (CanUseFlask())
            {
                DrinkXixianFlask();
            }
        }
    }

    public bool HasEquippedflask()
    {
        return HasUnlockedFlask() && GetInsourceCount() > 0;
    }

    public void ResetProgress()
    {
        unlockedFlask = false;
        _unlockedInsources.Clear();
        ManageUnlockedInsources();
        openedFlask = false;
    }
    public void GrantAllProgress()
    {
        unlockedFlask = true;
        openedFlask = true;
        _unlockedInsources.Clear();
        IEnumerable<ModItem> insources = ModContent.GetContent<InsourceItem>();
        foreach (var insource in insources)
        {
            _unlockedInsources.Add(insource.Item);
        }

        ManageUnlockedInsources();
    }

    public bool CanUseFlask()
    {
        if (!unlockedFlask)
            return false;
        return !Player.HasBuff<CannotUseFlask>() && !Player.HasBuff(BuffID.PotionSickness);
    }

    public bool HasUnlockedFlask()
    {
        return unlockedFlask;
    }

    public void UnlockFlask()
    {
        if (unlockedFlask)
            return;

        unlockedFlask = true;
    }

    public int GetInsourceCount()
    {
        var insources = GetInsources();
        int insoureCount = 0;
        for (int i = 0; i < maxInsourceCount && i < insources.Count; i++)
        {
            insoureCount++;
      
        }
        return insoureCount;

    }
    public int InsourceCount
    {
        get
        {
            var insources = GetInsources();
            int insoureCount = 0;
            for (int i = 0; i < maxInsourceCount && i < insources.Count; i++)
            {
                insoureCount++;
            }
            return insoureCount;
        }
    }

    /// <summary>
    /// Drinks the xixian flask, applying cooldowns afterward. 
    /// </summary>
    public void DrinkXixianFlask()
    {
        ProcFlaskEffects();
        float time = insourceTime;
        ArmorStatsPlayer statsPlayer = Player.GetModPlayer<ArmorStatsPlayer>();
        time *= (1f - statsPlayer.insourceTimeBonus);
        time += insourceSecondsBonusPerInsource * InsourceCount;

        Player.AddBuff(ModContent.BuffType<CannotUseFlask>(), insourceTime);
        Player.AddBuff(BuffID.PotionSickness, insourceTime);
        OnProc?.Invoke(Player);
    }

    /// <summary>
    /// Triggers flask effects, this will NOT apply cooldowns.
    /// </summary>
    public void ProcFlaskEffects()
    {
        var insources = GetInsources();
        for (int i = 0; i < maxInsourceCount && i < insources.Count; i++)
        {
            var item = insources[i];
            if (item.ModItem is InsourceItem myInsource)
            {
                myInsource.PreUseInsource(this);
                AddStack(item.type);
            }
        }
        for (int i = 0; i < maxInsourceCount && i < insources.Count; i++)
        {
            var item = insources[i];
            if (item.ModItem is InsourceItem myInsource)
            {
                myInsource.UseInsource(this);
            }
        }
        SoundStyle xixianFlaskUseSound = SoundID.Item3;
        SoundEngine.PlaySound(xixianFlaskUseSound);
    }


    public bool HasUnlocked(Item item)
    {
        return _itemTypes.Contains(item.type);
    }

    public void UnlockInsource(Item item)
    {
        _unlockedInsources.Add(item);
        ManageUnlockedInsources();
    }

    private void ManageUnlockedInsources()
    {
        _unlockedInsources.RemoveAll(x => x.IsAir);
        _unlockedInsources = _unlockedInsources.Distinct().ToList();
        _itemTypes.Clear();
        foreach (var item in _unlockedInsources)
        {
            _itemTypes.Add(item.type);
        }
    }

    public List<Item> GetInsources()
    {
        return _insources;
    }

    public void SetInsourceAtIndex(Item item, int index)
    {
        List<Item> insources = GetInsources();
        while (insources.Count <= index)
        {
            Item emptyItem = new Item();
            emptyItem.SetDefaults(ItemID.None);
            insources.Add(emptyItem);
        }
        insources[index] = item;
    }

    public Item GetInsourceAtIndex(int index)
    {
        List<Item> insources = GetInsources();
        if (insources.Count > index)
        {
            return insources[index];
        }
        Item air = new Item(0);
        air.SetDefaults(ItemID.None);
        return air;
    }

    public override void SaveData(TagCompound tag)
    {
        base.SaveData(tag);
        tag["insources"] = _insources;
        tag["unlockedinsources"] = _unlockedInsources;
        tag["unlockedFlask"] = unlockedFlask;
        tag["openedFlask"] = openedFlask;
    }

    public override void LoadData(TagCompound tag)
    {
        base.LoadData(tag);
        var insources = tag.Get<List<Item>>("insources");
        _insources = insources;

        var unlockedinsources = tag.Get<List<Item>>("unlockedinsources");
        _unlockedInsources = unlockedinsources;
        ManageUnlockedInsources();

        unlockedFlask = tag.GetBool("unlockedFlask");
        openedFlask = tag.GetBool("openedFlask");
    }
}
