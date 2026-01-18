using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace WeatherReport.Content.Projectiles
{
	public class Tier500GreatswordBeam : ModProjectile
	{
		public override string Texture => "Terraria/Images/Projectile_684";

		public override void SetDefaults()
		{
			Projectile.width = 64;
			Projectile.height = 64;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.extraUpdates = 0;
			Projectile.timeLeft = 40;
			Projectile.aiStyle = 0;
			Projectile.scale = 1.2f;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 10;
		}

		public override void AI()
		{
			Projectile.rotation = Projectile.velocity.ToRotation();
			Projectile.velocity *= 0.98f;
			Lighting.AddLight(Projectile.Center, Color.OrangeRed.ToVector3() * 0.6f);
		}
	}
}
