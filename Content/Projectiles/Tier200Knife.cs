using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace WeatherReport.Content.Projectiles
{
	public class Tier200Knife : ModProjectile
	{
		public override string Texture => "Terraria/Images/Projectile_57";

		public override void SetDefaults()
		{
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.aiStyle = 2;
			AIType = ProjectileID.ThrowingKnife;
			Projectile.penetrate = 5;
			Projectile.timeLeft = 300;
			Projectile.tileCollide = true;
			Projectile.ignoreWater = true;
		}

		public override void AI()
		{
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			Projectile.velocity.Y += 0.12f;
		}
	}
}
