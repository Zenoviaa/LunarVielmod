using Stellamod.Common.XixianFlaskSystem;
using Stellamod.Content.CommonMaterials;
using Terraria.ID;

namespace Stellamod.Items.Insources;


public class HiveheartInsource : InsourceItem
{
    public override int GetAddedTime()
    {
        return 60 * 15;
    }

    public override void UseInsource(FlaskPlayer flaskPlayer)
    {
        base.UseInsource(flaskPlayer);
        flaskPlayer.honeyStacks++;
   
    }
    public override void AddRecipes()
    {
        base.AddRecipes();
        this.RegisterBrew<RadiantNectar, BlankBrooch>();
    }
}
