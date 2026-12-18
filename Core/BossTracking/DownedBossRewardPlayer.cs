using Stellamod.Core.BossCompletePopupSystem;
using System.IO;
using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Stellamod.Core.BossTracking;

public class DownedBossRewardPlayer : ModPlayer
{
    public bool[] claimedRegularRewards = new bool[64];
    public bool[] claimedMasterRewards = new bool[64];
    public bool[] claimedNoHit = new bool[64];
    public bool[] hasNoHit = new bool[64];
    public bool[] hasAlerted = new bool[64];
    private void InitializeIfNeeded()
    {
        claimedRegularRewards ??= new bool[64];
        claimedMasterRewards ??= new bool[64];
        claimedNoHit ??= new bool[64];
        hasNoHit ??= new bool[64];
        hasAlerted ??= new bool[64];
        if (hasNoHit.Length < 64)
            hasNoHit = new bool[64];
        if (hasAlerted.Length < 64)
            hasAlerted = new bool[64];
    }

    public void ResetFlags()
    {
        InitializeIfNeeded();
        for (int i = 0; i < claimedNoHit.Length; i++)
        {
            claimedMasterRewards[i] = false;
            claimedNoHit[i] = false;
            claimedRegularRewards[i] = false;
            hasNoHit[i] = false;
            hasAlerted[i] = false;
        }
    }

    public override void PostUpdateMiscEffects()
    {
        base.PostUpdateMiscEffects();
        if (Main.myPlayer != Player.whoAmI)
            return;

        if (Main.GameUpdateCount % 30 != 0)
            return;

        for (var i = 0; i < hasAlerted.Length; i++)
        {
            if (!DownedBossTracker.IsDowned(i))
                continue;
            if (hasAlerted[i])
                continue;
            hasAlerted[i] = true;
            BossCompletePopup.StartText(new(LocalizationReferences.Mods.Stellamod.TownDialogue.BossComplete.GetTextValue(), 2));
        }
    }

    public override void PostHurt(Player.HurtInfo info)
    {
        base.PostHurt(info);
        Player.ClearBuff(ModContent.BuffType<Flawless>());
    }

    public override void SaveData(TagCompound tag)
    {
        base.SaveData(tag);
        tag["claimedRegularRewards"] = claimedRegularRewards;
        tag["claimedMasterRewards"] = claimedMasterRewards;
        tag["claimedNoHit"] = claimedNoHit;
        tag["hasNoHit"] = hasNoHit;
        tag["hasAlerted"] = hasAlerted;
    }


    public override void LoadData(TagCompound tag)
    {
        base.LoadData(tag);
        claimedRegularRewards = tag.Get<bool[]>("claimedRegularRewards");
        claimedMasterRewards = tag.Get<bool[]>("claimedMasterRewards");
        claimedNoHit = tag.Get<bool[]>("claimedNoHit");
        hasNoHit = tag.Get<bool[]>("hasNoHit");
        hasAlerted = tag.Get<bool[]>("hasAlerted");
        InitializeIfNeeded();

    }

    public static void HandleBossDownedMessage(BinaryReader reader, int whoAmI)
    {
        int flag = reader.ReadInt32();
        DisplayNoHit(flag);
    }

    public static void DisplayNoHit(int flag)
    {
        DownedBossRewardPlayer rwardPlayer = Main.LocalPlayer.GetModPlayer<DownedBossRewardPlayer>();
        if (rwardPlayer.Player.HasBuff(ModContent.BuffType<Flawless>()))
        {
            rwardPlayer.hasNoHit[flag] = true;
            string text = LangText.Common("NoHit");
            int c = CombatText.NewText(rwardPlayer.Player.getRect(), Color.White, text, true);
            Main.combatText[c].lifeTime *= 3;
            rwardPlayer.Player.ClearBuff(ModContent.BuffType<Flawless>());
        }
    }
}