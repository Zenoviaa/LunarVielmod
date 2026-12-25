using Stellamod.Content.Areas.Cinderspark.AccCS;
using Stellamod.Core.SwingSystem;
using System;
using System.IO;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Stellamod.Core.ElementalEnchantmentSystem;
public class ElementalEnchanterGlobalProjectile : GlobalProjectile
{
    float _oldRot;
    float _traveledRotation;
    bool _firedProj;
    public override bool InstancePerEntity => true;
    public ElementEnchantment elementEnchantment;
    public override void OnSpawn(Projectile projectile, IEntitySource source)
    {
        base.OnSpawn(projectile, source);
   
        elementEnchantment = projectile.PlayerOwner.HeldItem.ElementEnchantment;
        if (projectile.PlayerOwner.GetModPlayer<DragoncrestMoldPlayer>().hasDragonCrestMold)
            elementEnchantment = ElementEnchantment.Radiance;
        if (!ElementalEnchanterHelper.AppliesTo(elementEnchantment, projectile.PlayerOwner.HeldItem))
        {
            elementEnchantment = ElementEnchantment.None;
            return;
        }
        _firedProj = false;
        //_firedProj = false;
    }

    public override void SendExtraAI(Projectile projectile, BitWriter bitWriter, BinaryWriter binaryWriter)
    {
        base.SendExtraAI(projectile, bitWriter, binaryWriter);
        binaryWriter.Write((byte)elementEnchantment);
    }

    public override void ReceiveExtraAI(Projectile projectile, BitReader bitReader, BinaryReader binaryReader)
    {
        base.ReceiveExtraAI(projectile, bitReader, binaryReader);
        elementEnchantment = (ElementEnchantment)binaryReader.ReadByte();
    }

    public override void PostDraw(Projectile projectile, Color lightColor)
    {
        base.PostDraw(projectile, lightColor);
        DrawTrailing(projectile);
    }

    public override void AI(Projectile projectile)
    {
        base.AI(projectile);
        SwingingElementalParticles(projectile);
        ElementalEffect(projectile);
    }


    void ElementalEffect(Projectile projectile)
    {
        if (elementEnchantment == ElementEnchantment.None)
            return;
        BaseSwingProjectileV2 swingProject = null;
        if (projectile.ModProjectile is BaseSwingProjectileV2 sp)
        {
            swingProject = sp;
        }
        switch (elementEnchantment)
        {
            case ElementEnchantment.Uvilis:
                if (swingProject != null && !_firedProj && swingProject.EasedInterpolant >= 0.5f)
                {
                    if (projectile.owner == Main.myPlayer)
                    {
                        var firer = ProjFirer.From<UvilisWave>(projectile);
                        firer.position = projectile.PlayerOwner.Center;
                        firer.velocity = projectile.velocity.Resize(18);
                        firer.damage /= 2;
                        firer.knockback /= 2F;
                        firer.New();
                        _firedProj = true;
                    }
                }
                break;
            case ElementEnchantment.Phantasmal:
                if (swingProject != null && !_firedProj && swingProject.EasedInterpolant >= 0.75f)
                {
                    if (projectile.owner == Main.myPlayer)
                    {
                        swingProject.AfterImageProjectile();
                        _firedProj = true;
                    }
                }
                break;
        }

    }
    void SwingingElementalParticles(Projectile projectile)
    {
        if (elementEnchantment == ElementEnchantment.None)
            return;
        _traveledRotation += MathF.Abs(projectile.rotation - _oldRot);
        _oldRot = projectile.rotation;
        if (_traveledRotation < 0.1f)
            return;
        _traveledRotation -= 0.1f;
        ElementalParticles(projectile);
    }
  

    void ElementalParticles(Projectile projectile)
    {
        if (projectile.ModProjectile is not IElementalTrail elementalTrail)
            return;
        var parameters = elementalTrail.GetTrailParameters();
        BaseSwingProjectileV2 swingProject = null;
        if(projectile.ModProjectile is BaseSwingProjectileV2 sp )
        {
            swingProject = sp;
        }
     
        switch (elementEnchantment)
        {
            case ElementEnchantment.Radiance:
                swingProject?.outlineColor = Color.OrangeRed;
                projectile.light = 0.7f;
                ElementalEnchanterHelper.RadianceParticles(parameters);
                break;

            case ElementEnchantment.Uvilis:
                swingProject?.outlineColor = Color.Aqua;
                projectile.light = 0.7f;
                ElementalEnchanterHelper.UvilisParticles(parameters);
                break;

            case ElementEnchantment.Deeya:
                swingProject?.outlineColor = Color.Magenta;
                projectile.light = 0.7f;
                ElementalEnchanterHelper.DeeyaParticles(parameters);
                break;


            case ElementEnchantment.Phantasmal:
                swingProject?.outlineColor = Color.Turquoise;
                projectile.light = 0.7f;
                ElementalEnchanterHelper.PhantasmalParticles(parameters);
                break;
        }
    }

    void DrawTrailing(Projectile projectile)
    {
        if (elementEnchantment == ElementEnchantment.None)
            return;
        if (projectile.ModProjectile is not IElementalTrail elementalTrail)
            return;

        var parameters = elementalTrail.GetTrailParameters();
        ElementalEnchanterHelper.DrawTrail(parameters, elementEnchantment);
    }

    public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone)
    {
        base.OnHitNPC(projectile, target, hit, damageDone);
        switch (elementEnchantment)
        {
            case ElementEnchantment.Radiance:
                target.AddBuff(BuffID.OnFire3, 60);
                break;
            case ElementEnchantment.Deeya:
                target.AddBuff(ModContent.BuffType<DeeyaWeakness>(), 120);
                break;
        }
    }
}
