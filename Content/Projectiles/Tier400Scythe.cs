using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ModLoader;

namespace WeatherReport.Content.Projectiles
{
    public class Tier400Scythe : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_274";

        private const int Lifetime = 24;

        public override void SetDefaults()
        {
            Projectile.width = 80;
            Projectile.height = 80;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = Lifetime;
            Projectile.aiStyle = 0;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            if (!owner.active || owner.dead)
            {
                Projectile.Kill();
                return;
            }

            if (Projectile.localAI[0] == 0f)
            {
                Projectile.localAI[0] = 1f;
                Projectile.rotation = Projectile.ai[0] - MathHelper.ToRadians(45f);
                Projectile.Center = new Vector2(Projectile.ai[1], Projectile.ai[2]);
            }

            float progress = 1f - (Projectile.timeLeft / (float)Lifetime);
            float swing = MathHelper.ToRadians(90f);
            Projectile.rotation = (Projectile.ai[0] - MathHelper.ToRadians(45f)) + swing * progress;
            Projectile.scale = 1.1f + 0.2f * (float)Math.Sin(progress * MathHelper.Pi);
            Lighting.AddLight(Projectile.Center, Color.Purple.ToVector3() * 0.4f);
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            // Extend melee range slightly along the blade direction
            Vector2 bladeDir = Projectile.rotation.ToRotationVector2();
            Rectangle expanded = new Rectangle((int)(Projectile.Center.X - 60), (int)(Projectile.Center.Y - 60), 120, 120);
            return expanded.Intersects(targetHitbox);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = ModContent.Request<Texture2D>(Texture).Value;
            Vector2 origin = new Vector2(10f, texture.Height / 2f); // handle near left edge
            Vector2 drawPos = Projectile.Center - Main.screenPosition;
            Main.EntitySpriteDraw(texture, drawPos, null, lightColor, Projectile.rotation, origin, Projectile.scale, SpriteEffects.None, 0);
            return false;
        }
    }
}
