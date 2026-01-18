using System;
using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using WeatherReport.Content.Utilities;

namespace WeatherReport.Content.Players
{
	public class UnlockPlayer : ModPlayer
	{
		public bool Tier100Unlocked;
		public bool Tier200Unlocked;
		public bool Tier300Unlocked;
		public bool Tier400Unlocked;
		public bool Tier500Unlocked;

		public float BestWeaponPower { get; private set; }

		public int HighestUnlockedTier
		{
			get
			{
				if (Tier500Unlocked) return 500;
				if (Tier400Unlocked) return 400;
				if (Tier300Unlocked) return 300;
				if (Tier200Unlocked) return 200;
				if (Tier100Unlocked) return 100;
				return 0;
			}
		}

        public override void PostUpdate()
        {
            RefreshPower(WeaponPowerHelper.GetBestWeaponPower(Player));
        }

        public void RefreshPower(float power)
		{
			BestWeaponPower = power;
			ApplyUnlocks(power);
		}

		private void ApplyUnlocks(float power)
		{
			if (power >= 100f) Tier100Unlocked = true;
			if (power >= 200f) Tier200Unlocked = true;
			if (power >= 300f) Tier300Unlocked = true;
			if (power >= 400f) Tier400Unlocked = true;
			if (power >= 500f) Tier500Unlocked = true;
		}

		public override void SaveData(TagCompound tag)
		{
			tag[nameof(Tier100Unlocked)] = Tier100Unlocked;
			tag[nameof(Tier200Unlocked)] = Tier200Unlocked;
			tag[nameof(Tier300Unlocked)] = Tier300Unlocked;
			tag[nameof(Tier400Unlocked)] = Tier400Unlocked;
			tag[nameof(Tier500Unlocked)] = Tier500Unlocked;
		}

		public override void LoadData(TagCompound tag)
		{
			Tier100Unlocked = tag.GetBool(nameof(Tier100Unlocked));
			Tier200Unlocked = tag.GetBool(nameof(Tier200Unlocked));
			Tier300Unlocked = tag.GetBool(nameof(Tier300Unlocked));
			Tier400Unlocked = tag.GetBool(nameof(Tier400Unlocked));
			Tier500Unlocked = tag.GetBool(nameof(Tier500Unlocked));
		}
	}
}
