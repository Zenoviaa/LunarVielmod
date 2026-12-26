using Stellamod.Core.Bases;
using Stellamod.Core.LunarLightingSystem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ModLoader;

namespace Stellamod.Content.Areas.SpringHills.Items;

public class IvythornLantern : BaseLanternItem
{
    public override string Texture => AssetReferences.Assets.Textures.SpringHills.Items.IvythornLantern.KEY;
    public override void SetDefaults()
    {
        base.SetDefaults();
        Item.buffType = ModContent.BuffType<IvythornLanternBuff>();
        Item.shoot = ModContent.ProjectileType<IvythornLanternProjectile>();
    }
}

public class IvythornLanternProjectile : BaseLanternProjectile<IvythornLanternBuff>
{
    public override string Texture => AssetReferences.Assets.Textures.SpringHills.Items.IvythornLantern.KEY;
    private ConeLight _coneLight;
    public override void SetDefaults()
    {
        base.SetDefaults();
        FlashlightLength = 700 * 0.66f;
        FlashlightWidth = 760 * 0.66f;
    }
    protected override ILight GetLight()
    {
        _coneLight ??= new ConeLight();
        return _coneLight;
    }
}

public class IvythornLanternBuff: ModBuff
{
    public override string Texture => AssetReferences.Assets.Textures.SpringHills.Items.IvythorningLantern.KEY;
    public override void SetStaticDefaults()
    {
        Main.buffNoTimeDisplay[Type] = true;
        Main.lightPet[Type] = true;
    }

    public override void Update(Player player, ref int buffIndex)
    {
        bool unused = false;
        player.BuffHandle_SpawnPetIfNeededAndSetTime(buffIndex, ref unused, ModContent.ProjectileType<IvythornLanternProjectile>());
    }
}