using ReLogic.Content;
using Stellamod.Core.StampSystem;
using System.IO;
using System.Linq;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Stellamod.Core.CutawayHoleSystem;


[Autoload(Side = ModSide.Client)]
public class CutawayHolePreview : ModSystem
{
    public override void PostDrawTiles()
    {
        base.PostDrawTiles();
        if(Main.LocalPlayer.HeldItem.ModItem is ACutawayHoleItem holeItem)
        {
            Main.spriteBatch.Begin();
            foreach(CutawayHoleSystem.StampData data in CutawayHoleSystem.Instance)
            {
                var item = CutawayHoleLoader.Items[data.data.Type];
                var drawer = SpritebatchDrawer.FromTextureWhite(item.CutawayHoleTextureAsset);
                drawer.VerticalFrame(data.data.Frame, item.VariantCount);
                drawer.CenterOrigin();
                drawer.worldPosition = data.tilePoint.ToWorldCoordinates();
                drawer.color = Color.Red * ExtraMath.Osc(0.3f, 0.6f, speed: 4);
                Main.spriteBatch.Draw(drawer);
            }
            foreach (CutawayHoleSystem.StampData data in CutawayHoleSystem.Instance)
            {
                var drawer = SpritebatchDrawer.FromTextureWhite(AssetReferences.Assets.GlowMasks.WhiteSquare.Asset);
                //drawer.VerticalFrame(data.data.Frame, item.VariantCount);
                drawer.CenterOrigin();
                drawer.worldPosition = data.tilePoint.ToWorldCoordinates();
                drawer.color = Color.White * ExtraMath.Osc(0.3f, 0.6f, speed: 4);
                Main.spriteBatch.Draw(drawer);
            }
            var item2 = CutawayHoleLoader.Items[holeItem.CutawayType];
            var drawer2 = SpritebatchDrawer.FromTextureWhite(item2.CutawayHoleTextureAsset);
            drawer2.VerticalFrame(holeItem.FrameToPlace, item2.VariantCount);
            drawer2.CenterOrigin();
            drawer2.worldPosition = Main.MouseWorld.ToTileCoordinates().ToWorldCoordinates();
            drawer2.color = Color.Green * ExtraMath.Osc(0.3f, 0.6f, speed: 4);
            Main.spriteBatch.Draw(drawer2);
            Main.spriteBatch.End();
        }
        if (Main.LocalPlayer.HeldItem.ModItem is CutawayHoleEraser eraser)
        {
            Main.spriteBatch.Begin();
            foreach (CutawayHoleSystem.StampData data in CutawayHoleSystem.Instance)
            {
                var item = CutawayHoleLoader.Items[data.data.Type];
                var drawer = SpritebatchDrawer.FromTextureWhite(item.CutawayHoleTextureAsset);
                drawer.VerticalFrame(data.data.Frame, item.VariantCount);
                drawer.CenterOrigin();
                drawer.worldPosition = data.tilePoint.ToWorldCoordinates();
                drawer.color = Color.Red * ExtraMath.Osc(0.3f, 0.6f, speed: 4);
                Main.spriteBatch.Draw(drawer);
            }
            foreach (CutawayHoleSystem.StampData data in CutawayHoleSystem.Instance)
            {
                var drawer = SpritebatchDrawer.FromTextureWhite(AssetReferences.Assets.GlowMasks.WhiteSquare.Asset);
                //drawer.VerticalFrame(data.data.Frame, item.VariantCount);
                drawer.CenterOrigin();
                drawer.worldPosition = data.tilePoint.ToWorldCoordinates();
                drawer.color = Color.White * ExtraMath.Osc(0.3f, 0.6f, speed: 4);
                Main.spriteBatch.Draw(drawer);
            }

            var drawer2 = SpritebatchDrawer.FromTextureWhite(AssetReferences.Assets.GlowMasks.WhiteSquare.Asset);
            drawer2.CenterOrigin();
            drawer2.worldPosition = Main.MouseWorld.ToTileCoordinates().ToWorldCoordinates();
            drawer2.color = Color.Green * ExtraMath.Osc(0.3f, 0.6f, speed: 4);
            Main.spriteBatch.Draw(drawer2);
            Main.spriteBatch.End();
        }

    }
}

public class CutawayHoleEraser : ModItem
{
    public override string Texture => AssetReferences.Assets.Textures.UI.DevTools.HoleEraser.KEY;
    public override void SetDefaults()
    {
        base.SetDefaults();
        Item.useTurn = true;
        Item.autoReuse = true;
        Item.useStyle = ItemUseStyleID.Swing;
        Item.useAnimation = Item.useTime = 32;
    }

    public override bool? UseItem(Player player)
    {
        if (Main.myPlayer == player.whoAmI)
        {
            float mouseX = Main.MouseWorld.X;
            float mouseY = Main.MouseWorld.Y;//(int)(Main.MouseWorld.Y / 16);

            Vector2 proposedPosition = new Vector2(mouseX, mouseY);
            CutawayHoleSystem.Instance.KillStamp(proposedPosition.ToTileCoordinates());
        }
        return true;
    }
}
public abstract class ACutawayHoleItem : ModItem
{
    public abstract Asset<Texture2D> CutawayHoleTextureOutlinerAsset { get; }
    public abstract Asset<Texture2D> CutawayHoleTextureAsset { get; }
    public abstract int VariantCount { get; }
    public int FrameToPlace;
    public int CutawayType { get; set; }
    public override void SetDefaults()
    {
        base.SetDefaults();
        Item.useTurn = true;
        Item.autoReuse = true;
        Item.useStyle = ItemUseStyleID.Swing;
        Item.useAnimation = Item.useTime = 15;
    }

    public override bool AltFunctionUse(Player player)
    {
        return true;
    }

    public override bool? UseItem(Player player)
    {
        if(Main.myPlayer == player.whoAmI)
        {
            if (player.altFunctionUse == 2)
            {
                FrameToPlace++;
                FrameToPlace %= VariantCount;
            }
            else
            {
                float mouseX = Main.MouseWorld.X;
                float mouseY = Main.MouseWorld.Y;//(int)(Main.MouseWorld.Y / 16);

                Vector2 proposedPosition = new Vector2(mouseX, mouseY);
                CutawayHoleSystem.Instance.PlaceStamp(proposedPosition.ToTileCoordinates(), new CutawayHoleData(
                    proposedPosition.ToTileCoordinates(),
                    (byte)CutawayType,
                    (byte)FrameToPlace));
            }
        }

        return true;
    }
}

public record struct CutawayHoleData(Point TilePoint, byte Type, byte Frame);
public class CutawayHoleSystem : AStampSystem<CutawayHoleData>
{
    public override CutawayHoleData NetReceive(BinaryReader reader, Point tilePoint)
    {
        ushort startX = reader.ReadUInt16();
        ushort startY = reader.ReadUInt16();
        byte type = reader.ReadByte();
        byte frame = reader.ReadByte();
        return new CutawayHoleData(new Point(startX, startY), type, frame);
    }

    public override void NetSend(ModPacket writer, CutawayHoleData data)
    {
        writer.Write((ushort)data.TilePoint.X);
        writer.Write((ushort)data.TilePoint.Y);
        writer.Write(data.Type);
        writer.Write(data.Frame);
    }
}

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

public class CutawayHoleSerializer : TagSerializer<CutawayHoleData, TagCompound>
{
    public override CutawayHoleData Deserialize(TagCompound tag)
    {
        var start = tag.Get<Point>("CTP");
        var type = tag.Get<string>("CType");
        var frame = tag.Get<byte>("CFrame");
        return new(start, (byte)NameToType(type), frame);
    }

    public override TagCompound Serialize(CutawayHoleData value)
    {
        return new TagCompound
        {
            ["CTP"] = value.TilePoint,
            ["CType"] = TypeToName(value.Type),
            ["CFrame"] = value.Frame
        };
    }

    public int NameToType(string name)
    {
        return CutawayHoleLoader.GetItemType(name);
    }

    public string TypeToName(int type)
    {
        return CutawayHoleLoader.GetItemName(type);
    }
}
