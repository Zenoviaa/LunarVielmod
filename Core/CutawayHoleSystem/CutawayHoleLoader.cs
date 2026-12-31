using System.Linq;
using Terraria.ModLoader;

namespace Stellamod.Core.CutawayHoleSystem;

public class CutawayHoleLoader : ModSystem
{
    public static ACutawayHoleItem[] Items;
    public override void PostAddRecipes()
    {
        base.PostAddRecipes();
        Items = ModContent.GetContent<ACutawayHoleItem>().ToArray();
        for (var i = 0; i < Items.Length; i++)
        {
            Items[i].CutawayType = i;
        }
    }
    public static int GetItemType(string name) => Find(name).CutawayType;
    public static string GetItemName(int type) => Items[type].Name;
    public static int ItemType<T>() where T : ACutawayHoleItem
    {
        return ModContent.GetInstance<T>().CutawayType;
    }

    public static ACutawayHoleItem Find(string name)
    {
        foreach (var item in Items)
        {
            if (item.Name == name)
                return item;
        }
        return null;
    }
}
