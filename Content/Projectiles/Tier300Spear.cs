using System;

using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace WeatherReport.Content.Projectiles
{
	public class Tier300Spear : ModProjectile
	{
		public override string Texture => "Terraria/Images/Projectile_636";

		public override void SetDefaults()
		{
			Projectile.width = 18;
			Projectile.height = 18;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 300;
			Projectile.tileCollide = true;
			Projectile.ignoreWater = true;
			Projectile.extraUpdates = 0;
			Projectile.aiStyle = 0;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 10;
		}

		public override void AI()
		{
			if (Projectile.localAI[0] == 0f)
			{
				Projectile.localAI[0] = 1f;
				Vector2 target = new Vector2(Projectile.ai[0], Projectile.ai[1]);
				if (target != Vector2.Zero)
				{
					float speed = Projectile.velocity.Length();
					Projectile.velocity = (target - Projectile.Center).SafeNormalize(Vector2.UnitY) * Math.Max(16f, speed);
				}
			}

			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			Projectile.velocity.Y += 0.3f;
		}
	}
}
