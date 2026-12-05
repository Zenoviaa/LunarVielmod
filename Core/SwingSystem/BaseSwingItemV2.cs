using Stellamod.Common.GunSystem;
using Stellamod.Common.MeleeSwingSystem;
using Stellamod.Common.MeteorHammerSystem;
using Stellamod.Common.StaminaSystem;
using Stellamod.Content.Scrolls;
using Stellamod.Common.Bases;
using Stellamod.Common.Tooltips;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Stellamod.Common.SwingSystem
{
    public interface IStaminaAttack
    {
        public string BasicEffectLocalizedText { get; }
        public string StaminaEffectLocalizedText { get; }
        public int StaminaCost { get; }
    }
    public class StaminaAttackExpandableTooltip : AbstractExpandingTooltip
    {
#pragma warning disable CS8632 // The annotation for nullable reference types should only be used in code within a '#nullable' annotations context.
        public override string? GetShiftHelpTooltip(Item item)
#pragma warning restore CS8632 // The annotation for nullable reference types should only be used in code within a '#nullable' annotations context.
        {
            if (item.ModItem == null)
                return null;
            bool noStamina = false;
            if (item.TryGetGlobalItem<ScrollGlobalItem>(out var g))
            {
                if (g.scroll != ScrollAbility._None)

                {
                    noStamina = true;
                }
            }

            if (noStamina)
                return null;

            if (item.ModItem is IStaminaAttack staminaAttack)
            {
                var expandingString = $"{UIUtils.GetStaminaIconString(staminaAttack.StaminaCost)}{LangText.Common("SpecialAttack")}";
                return expandingString;
            }

            return null;
        }

        public override void ModifyExpandableTooltips(Item item, List<TooltipLine> lines)
        {
            if (item.ModItem == null)
                return;
            bool noStamina = false;
            if (item.TryGetGlobalItem<ScrollGlobalItem>(out var g))
            {
                if (g.scroll != ScrollAbility._None)

                {
                    noStamina = true;
                }
                //    return;

            }

            Color noStaminaColor = new Color(50, 50, 50);

            TooltipLine line;
            if (item.ModItem is BaseSwingItemV2 swingItem)
            {
                line = new TooltipLine(Mod, "WeaponType", LangText.Common("WeaponType" + swingItem.meleeWeaponType.ToString()));
                line.OverrideColor = Color.GreenYellow;
                lines.Add(line);
            }

            if (item.ModItem is IStaminaAttack staminaAttack)
            {
                line = new TooltipLine(Mod, "BasicSlash", staminaAttack.BasicEffectLocalizedText);
                lines.Add(line);


                if (!noStamina)
                {
                    var staminaEffect = $"{UIUtils.GetStaminaIconString(staminaAttack.StaminaCost)}{staminaAttack.StaminaEffectLocalizedText}";
                    line = new TooltipLine(Mod, "StaminaSlash", staminaEffect);
                    line.OverrideColor = new Color(239, 163, 80);
                    lines.Add(line);
                }

            }
            else if (item.TryGetGlobalItem<CoolSwingGlobalItem>(out var cs) && cs.isMeleeSwingItem)
            {
                line = new TooltipLine(Mod, "WeaponType", LangText.Common("WeaponType" + cs.meleeWeaponType.ToString()));
                line.OverrideColor = Color.GreenYellow;
                lines.Add(line);

                line = new TooltipLine(Mod, "BasicSlash", LangText.Common("BasicSlash", LangText.Item(item.ModItem, "BasicSlash")));
                lines.Add(line);


                if (!noStamina)
                {
                    var staminaEffect = $"{UIUtils.GetStaminaIconString(cs.meleeSwingStaminaCost)}{LangText.Common("StaminaSlash", LangText.Item(item.ModItem, "StaminaSlash"))}";
                    line = new TooltipLine(Mod, "StaminaSlash", staminaEffect);
                    line.OverrideColor = new Color(239, 163, 80);
                    lines.Add(line);
                }

            }
            else if (item.IsMeteorHammer)
            {
                line = new TooltipLine(Mod, "WeaponType", LangText.Common("WeaponTypeMeteor"));
                line.OverrideColor = Color.GreenYellow;
                lines.Add(line);

                line = new TooltipLine(Mod, "BasicSlash", LangText.Common("BasicSlash", LangText.Item(item.ModItem, "BasicSlash")));
                lines.Add(line);


                if (!noStamina)
                {
                    var staminaEffect = $"{UIUtils.GetStaminaIconString(item.MeteorHammerStaminaCost)}{LangText.Common("StaminaSlash", LangText.Item(item.ModItem, "StaminaSlash"))}";
                    line = new TooltipLine(Mod, "StaminaSlash", staminaEffect);
                    line.OverrideColor = new Color(239, 163, 80);
                    lines.Add(line);
                }

            }
            if (item.ModItem is BaseGun gun)
            {
                line = new TooltipLine(Mod, "Gun", Helpers.LangText.Common("WeaponTypeGun"))
                {
                    OverrideColor = Color.LightGreen
                };
                lines.Add(line);
                line = new TooltipLine(Mod, "GunHelp", LangText.Common("GunHelp"))
                {
                    OverrideColor = Color.White
                };
                lines.Add(line);
            }
        }
    }
    public abstract class BaseSwingItemV2 : ModItem,
        IStaminaAttack
    {
        public int staminaProjectileShoot;
        public int staminaCost = 2;
        public float staminaDamageMultiplier;

        public MeleeWeaponType meleeWeaponType;

        public string BasicEffectLocalizedText
        {
            get
            {
                return LangText.Common("BasicSlash", LangText.Item(this, "BasicSlash"));
            }
        }

        public string StaminaEffectLocalizedText
        {
            get
            {
                return LangText.Common("StaminaSlash", LangText.Item(this, "StaminaSlash"));
            }
        }
        public int StaminaCost => staminaCost;

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            this.GetLocalization("BasicSlash", () => "");
            this.GetLocalization("StaminaSlash", () => "No Effect");
        }

        //Sealing the set defaults that are common across all things so we don't accidentally override
        public sealed override void SetDefaults()
        {
            base.SetDefaults();
            Item.damage = 8;
            Item.DamageType = DamageClass.Melee;
            Item.noUseGraphic = true;
            Item.noMelee = true;
            Item.useTime = 32;
            Item.useAnimation = 32;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 6;
            Item.rare = ItemRarityID.Blue;
            Item.shootSpeed = 10;
            staminaDamageMultiplier = 1;
            SetDefaults2();
        }

        public virtual void SetDefaults2()
        {

        }

        public virtual void ShootSwing(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            SwingPlayerV2 comboPlayer = player.GetModPlayer<SwingPlayerV2>();
            int combo = comboPlayer.ComboCounter;
            int dir = comboPlayer.ComboDirection;
            Projectile p = Projectile.NewProjectileDirect(source, position, velocity, type, damage, knockback,
                player.whoAmI, ai1: dir, ai2: combo);
            if (p.ModProjectile is BaseSwingProjectileV2 swingV2 || p.IsCoolSwing)
            {
                comboPlayer.IncreaseCombo();
            }

        }


        public virtual void ShootSwingStamina(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (type == -1)
                return;

            int staminaDamage = (int)(damage * staminaDamageMultiplier);
            //Only do the swinging initialization if it is a swing projectile lol
            var proj = ModContent.GetModProjectile(type);
            if (proj is BaseSwingProjectileV2)
            {
                StaminaNDashPlayer dashPlayer = player.GetModPlayer<StaminaNDashPlayer>();
                SwingPlayerV2 comboPlayer = player.GetModPlayer<SwingPlayerV2>();
                int combo = comboPlayer.StaminaComboCounter;
                int dir = comboPlayer.ComboDirection;

                Projectile p = Projectile.NewProjectileDirect(source, position, velocity, type, staminaDamage, knockback,
                    player.whoAmI, ai1: dir, ai2: combo);
                if (p.ModProjectile is BaseSwingProjectileV2 swingV2)
                {
                    comboPlayer.IncreaseCombo();
                    swingV2.isStaminaMove = true;
                    swingV2.Projectile.netUpdate = true;
                }
            }
            else
            {
                ShootStaminaProj(player, source, position, velocity, type, staminaDamage, knockback);
            }
            PixelPrimitiveCircleFactory.CreateGenericInBoom(player.Center, Color.White, Color.White, 24, 128);
        }

        protected virtual void ShootStaminaProj(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);
        }
        public override bool CanUseItem(Player player)
        {
            StaminaNDashPlayer comboPlayer = player.GetModPlayer<StaminaNDashPlayer>();
            if (player.altFunctionUse == 2 && !comboPlayer.CanConsume(staminaCost))
            {
                return false;
            }

            return base.CanUseItem(player);
        }
        public override bool AltFunctionUse(Player player)
        {
            return true;
        }

        public sealed override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            StaminaNDashPlayer dashPlayer = player.GetModPlayer<StaminaNDashPlayer>();
            SwingPlayerV2 comboPlayer = player.GetModPlayer<SwingPlayerV2>();
            if (player.altFunctionUse == 2)
            {
                if (dashPlayer.CanConsume(staminaCost))
                {
                    dashPlayer.Consume(staminaCost);
                    player.GetModPlayer<StaminaNDashPlayer>().StaminaEffects(player);
                    ShootSwingStamina(player, source, position, velocity, staminaProjectileShoot, damage, knockback);
                }

            }
            else
            {
                ShootSwing(player, source, position, velocity, type, damage, knockback);
            }

            return false;
        }
    }
}
