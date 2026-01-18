using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using WeatherReport.Content.Items;

namespace WeatherReport.Content.Utilities
{
	public static class WeaponPowerHelper
	{
		public static float GetBestWeaponPower(Player player)
		{
			float best = 0f;
			float second = 0f;

			for (int i = 0; i < player.inventory.Length; i++)
			{
				Item item = player.inventory[i];

				if (item == null || item.damage <= 0 || item.ammo != AmmoID.None || item.DamageType == DamageClass.Default)
				{
					continue;
				}

				if (item.ModItem is TutorialSword)
				{
					continue;
				}

				float useTime = Math.Max(1f, item.useTime);
				float power = item.damage * (60f / useTime);

				if (power > best)
				{
					second = best;
					best = power;
				}
				else if (power > second)
				{
					second = power;
				}
			}

			if (best <= 0f)
			{
				return 0f;
			}

			return (best + second) * 0.5f;
		}
	}
}
