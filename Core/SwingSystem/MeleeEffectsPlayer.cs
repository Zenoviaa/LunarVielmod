using System.Collections.Generic;
using Terraria.ModLoader;

namespace Stellamod.Core.SwingSystem;

public class MeleeEffectsPlayer : ModPlayer
{
    public List<AbstractMeleeAddon> addons = new List<AbstractMeleeAddon>();
    public int safunaiChainBonus;
    public int steinWordBonus;
    public float steinDistanceBonus;
    public float noProjectionDamageBonus;
    public float projectionOnlyDamageBonus;
    public bool noOwnerHitCheck;
    public bool smokyPendant;
    public bool superExtender;


    public override void ResetEffects()
    {
        base.ResetEffects();
        noOwnerHitCheck = false;
        safunaiChainBonus = 0;
        steinDistanceBonus = 0f;
        noProjectionDamageBonus = 0f;
        projectionOnlyDamageBonus = 0f;
        steinWordBonus = 0;
        smokyPendant = false;
        superExtender = false;
        addons ??= new List<AbstractMeleeAddon>();
        addons.Clear();
    }
}
