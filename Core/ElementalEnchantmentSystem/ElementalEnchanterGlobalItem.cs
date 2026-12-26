using Stellamod.Core.Shaders;
using Stellamod.Core.Tooltips;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Stellamod.Core.ElementalEnchantmentSystem;

public class ElementalEffectTooltip : AbstractExpandingTooltip
{
    public override void ModifyExpandableTooltips(Item item, List<TooltipLine> lines)
    {
        var elementEnchantment = item.ElementEnchantment;
        if (elementEnchantment == ElementEnchantment.None)
            return;
        var isRanged = ElementalEnchanterHelper.IsRanged(item);
        var text = isRanged ? ElementalEnchanterGlobalItem.ElementRangedTextLookup[elementEnchantment]() : ElementalEnchanterGlobalItem.ElementMeleeTextLookup[elementEnchantment]();
        var line = new TooltipLine("Enchanted", LangText.Common("Enchanted", elementEnchantment.ToString(), text));
        line.OverrideColor = Color.LightGreen;
        lines.Add(line);
    }
}

public class ElementalEnchanterGlobalItem : GlobalItem
{
    public const string SAVE_KEY = "elementEnchantment";
    public override bool InstancePerEntity => true;
    public ElementEnchantment elementEnchantment;
    public static readonly Dictionary<ElementEnchantment, (Color, Color)> ElementColorLookup = new()
    {
        { ElementEnchantment.Radiance, new(Color.OrangeRed, Color.Red) },
        { ElementEnchantment.Uvilis, new(Color.LightSeaGreen, Color.DarkSeaGreen) },
        { ElementEnchantment.Deeya, new(Color.Magenta, Color.DarkRed) },
        { ElementEnchantment.Phantasmal, new(Color.Turquoise, Color.DarkGreen) },
        { ElementEnchantment.Hex, new(Color.Lavender, Color.DarkViolet) },
        { ElementEnchantment.Bloodlet, new(Color.Red, Color.DarkRed) },
        { ElementEnchantment.Natural, new(Color.Olive, Color.DarkOliveGreen) },
    };


    public static readonly Dictionary<ElementEnchantment, Func<string>> ElementMeleeTextLookup = new()
    {
        { ElementEnchantment.Radiance,  () => LangText.Common("RadianceEnchantmentMelee") },
        { ElementEnchantment.Uvilis, () => LangText.Common("UvilisEnchantmentMelee") },
        { ElementEnchantment.Deeya,  () => LangText.Common("DeeyaEnchantmentMelee") },
        { ElementEnchantment.Phantasmal,  () => LangText.Common("PhantasmalEnchantmentMelee") },
        { ElementEnchantment.Hex,  () => LangText.Common("HexEnchantmentMelee") },
        { ElementEnchantment.Bloodlet,  () => LangText.Common("BloodletEnchantmentMelee") },
        { ElementEnchantment.Natural,  () => LangText.Common("NaturalEnchantmentMelee") },
    };


    public static readonly Dictionary<ElementEnchantment, Func<string>> ElementRangedTextLookup = new()
    {
        { ElementEnchantment.Radiance,  () => LangText.Common("RadianceEnchantmentRanged") },
        { ElementEnchantment.Uvilis, () => LangText.Common("UvilisEnchantmentRanged") },
        { ElementEnchantment.Deeya,  () => LangText.Common("DeeyaEnchantmentRanged") },
        { ElementEnchantment.Phantasmal,  () => LangText.Common("PhantasmalEnchantmentRanged") },
        { ElementEnchantment.Hex,  () => LangText.Common("HexEnchantmentRanged") },
        { ElementEnchantment.Bloodlet,  () => LangText.Common("BloodletEnchantmentRanged") },
        { ElementEnchantment.Natural,  () => LangText.Common("NaturalEnchantmentRanged") },
    };
    public override float UseSpeedMultiplier(Item item, Player player)
    {
        var mult = 1f;
        switch (elementEnchantment)
        {
            case ElementEnchantment.Radiance:
                mult = 1.25f;
                break;
        }
        return base.UseSpeedMultiplier(item, player) * mult;
    }


    public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
    {
        base.ModifyTooltips(item, tooltips);

    }

    public override bool PreDrawInInventory(Item item, SpriteBatch spriteBatch, Vector2 position, Rectangle frame, Color drawColor, Color itemColor, Vector2 origin, float scale)
    {
        if (elementEnchantment == ElementEnchantment.None || !ElementColorLookup.ContainsKey(elementEnchantment))
            return base.PreDrawInInventory(item, spriteBatch, position, frame, drawColor, itemColor, origin, scale);

        var colors = ElementColorLookup[item.ElementEnchantment];
        DrawHelper.DrawAdvancedBroochGlow(item, spriteBatch, position, colors.Item1);

        var pass = AssetReferences.Assets.Effects.ElementalEnchanter.EnchantedAura.CreatePixelPass();
        pass.Parameters.time = Main.GlobalTimeWrappedHourly;

        pass.Parameters.topColor = colors.Item1.ToVector4();
        pass.Parameters.bColor = colors.Item2.ToVector4();
        pass.Apply();
        using(spriteBatch.Ctx(spriteBatch.Parameters with {  effect = pass.Shader, blendState = BlendState.Additive }))
        {
            var drawer = SpritebatchDrawer.FromTextureWhite(AssetReferences.Assets.Textures.Particle.EnchantAuraSmoke.Asset);
            drawer.worldPosition = position + Main.screenPosition;
            drawer.scale *= 0.37f;
            drawer.color *= ExtraMath.Osc(0.35f, 0.7f, speed: 2) * 0.7f;
            spriteBatch.Draw(drawer);
        }

  
        float sizeLimit = 32;
        var white = ShaderContent.GetInstance<SpriteWhiteShader>();
        using(spriteBatch.Ctx(spriteBatch.Parameters with { effect = white, blendState = BlendState.Additive }))
        {

            var i = 0;
            foreach (var offset in Vector2.CardinalOffsets)
            {
                var offset2 = offset;
                offset2 = offset2.RotatedBy(i * MathHelper.PiOver2 + Main.GlobalTimeWrappedHourly * 2.0f);
                Main.DrawItemIcon(spriteBatch, item, position + offset2 * scale * 6 , colors.Item1 * 0.6f, sizeLimit * ExtraMath.Osc(0.5f, 1f, speed: 2,i));
                i++;
            }

        }

        return base.PreDrawInInventory(item, spriteBatch, position, frame, drawColor, itemColor, origin, scale);
    }
    public override bool PreDrawInWorld(Item item, SpriteBatch spriteBatch, Color lightColor, Color alphaColor, ref float rotation, ref float scale, int whoAmI)
    {
        return base.PreDrawInWorld(item, spriteBatch, lightColor, alphaColor, ref rotation, ref scale, whoAmI);
    }
    public override void NetSend(Item item, BinaryWriter writer)
    {
        base.NetSend(item, writer);
        var globalItem = item.GetGlobalItem<ElementalEnchanterGlobalItem>();
        writer.Write((byte)globalItem.elementEnchantment);
    }

    public override void NetReceive(Item item, BinaryReader reader)
    {
        base.NetReceive(item, reader);
        var globalItem = item.GetGlobalItem<ElementalEnchanterGlobalItem>();
        globalItem.elementEnchantment = (ElementEnchantment)reader.ReadByte();
    }

    public override void SaveData(Item item, TagCompound tag)
    {
        base.SaveData(item, tag);
        tag[SAVE_KEY] = (byte)elementEnchantment;
    }

    public override void LoadData(Item item, TagCompound tag)
    {
        base.LoadData(item, tag);
        elementEnchantment = (ElementEnchantment)tag.Get<byte>(SAVE_KEY);
    }
}
