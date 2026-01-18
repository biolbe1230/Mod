using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace WeatherReport.Content.Projectiles
{
	public class Tier100Boomerang : ModProjectile
	{
		public override string Texture => "Terraria/Images/Projectile_52";

		public override void SetDefaults()
		{
			Projectile.width = 26;
			Projectile.height = 26;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.aiStyle = ProjAIStyleID.Boomerang;
			AIType = ProjectileID.EnchantedBoomerang;
			Projectile.penetrate = 6;
			Projectile.timeLeft = 600;
			Projectile.ignoreWater = true;
		}
	}
}
