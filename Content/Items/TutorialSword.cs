using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.DataStructures;
using WeatherReport.Content.Players;
using WeatherReport.Content.Projectiles;
using WeatherReport.Content.Utilities;

namespace WeatherReport.Content.Items
{ 
	// This is a basic item template.
	// Please see tModLoader's ExampleMod for every other example:
	// https://github.com/tModLoader/tModLoader/tree/stable/ExampleMod
	public class TutorialSword : ModItem
	{
		private int _currentTier;
		private int _selectedTier = -1;
		private static readonly int[] Tiers = { 0, 100, 200, 300, 400, 500 };

		// The Display Name and Tooltip of this item can be edited in the 'Localization/en-US_Mods.WeatherReport.hjson' file.
		public override void SetDefaults()
		{
			Item.damage = 1;
			Item.DamageType = DamageClass.Melee;
			Item.width = 40;
			Item.height = 40;
			Item.useTime = 32;
			Item.useAnimation = 32;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.knockBack = 6;
			Item.shoot = ProjectileID.None;
			Item.shootSpeed = 10f;
			Item.value = Item.buyPrice(silver: 1);
			Item.rare = ItemRarityID.Blue;	
			Item.UseSound = SoundID.Item1;
			Item.autoReuse = true;
		}
		public override void UpdateInventory (Player player)
		{
			UnlockPlayer unlocks = player.GetModPlayer<UnlockPlayer>();
			float power = WeaponPowerHelper.GetBestWeaponPower(player);
			unlocks.RefreshPower(power);
			float baseDamage = Math.Max(1, power);
			int highest = unlocks.HighestUnlockedTier;
			if (_selectedTier == -1)
			{
				_selectedTier = highest;
			}
			if (_selectedTier > highest)
			{
				_selectedTier = highest;
			}
			_currentTier = _selectedTier;
			ApplyTierStats();
			Item.damage = (int)Math.Max(1, baseDamage * GetTierDamageMultiplier(_currentTier));
		}

		public override bool AltFunctionUse(Player player) => true;

		public override bool CanUseItem(Player player)
		{
			if (player.altFunctionUse == 2)
			{
				int highest = player.GetModPlayer<UnlockPlayer>().HighestUnlockedTier;
				if (highest >= 0)
				{
					CycleTier(highest);
					if (Main.myPlayer == player.whoAmI)
					{
						Main.NewText($"Switched to {GetTierName(_currentTier)} form", Color.LimeGreen);
					}
				}
				return false;
			}

			return base.CanUseItem(player);
		}

		private void CycleTier(int highest)
		{
			int startIndex = Array.IndexOf(Tiers, _selectedTier);
			if (startIndex < 0) startIndex = 0;
			for (int i = 1; i <= Tiers.Length; i++)
			{
				int idx = (startIndex + i) % Tiers.Length;
				if (Tiers[idx] <= highest)
				{
					_selectedTier = Tiers[idx];
					_currentTier = _selectedTier;
					ApplyTierStats();
					return;
				}
			}
		}

		private static string GetTierName(int tier) => tier switch
		{
			0 => "Basic",
			100 => "Boomerang",
			200 => "Knife",
			300 => "Spear",
			400 => "Scythe",
			500 => "Greatsword",
			_ => tier.ToString()
		};

		private static float GetTierDamageMultiplier(int tier) => tier switch
		{
			0 => 1.0f,
			100 => 0.4f,
			200 => 0.5f,
			300 => 0.6f,
			400 => 1.35f,
			500 => 0.8f,
			_ => 1f
		};

		private void ApplyTierStats()
		{
			Item.noMelee = false;
			Item.noUseGraphic = false;
			Item.useStyle = ItemUseStyleID.Swing;

			switch (_currentTier)
			{
				case 0:
					Item.useTime = 32;
					Item.useAnimation = 32;
					Item.shoot = ProjectileID.None;
						Item.shootSpeed = 10f;
					Item.knockBack = 5f;
					break;
				case 100:
					Item.useTime = 42;
					Item.useAnimation = 22;
					Item.noMelee = true;
					Item.noUseGraphic = true;
					Item.shoot = ModContent.ProjectileType<Tier100Boomerang>();
					Item.shootSpeed = 14f;
					Item.knockBack = 6f;
					break;
				case 200:
					Item.useTime = 20;
					Item.useAnimation = 20;
					Item.noMelee = true;
					Item.noUseGraphic = true;
					Item.shoot = ModContent.ProjectileType<Tier200Knife>();
					Item.shootSpeed = 20f;
					Item.knockBack = 5.5f;
					break;
				case 300:
					Item.useTime = 22;
					Item.useAnimation = 18;
					Item.noMelee = true;
					Item.noUseGraphic = true;
					Item.shoot = ModContent.ProjectileType<Tier300Spear>();
					Item.shootSpeed = 20f;
					Item.knockBack = 6.5f;
					break;
				case 400:
					Item.useTime = 80;
					Item.useAnimation = 40;
					Item.noMelee = true;
					Item.noUseGraphic = true;
					Item.shoot = ModContent.ProjectileType<Tier400Scythe>();
					Item.shootSpeed = 0f;
					Item.knockBack = 8f;
					break;
				case 500:
					Item.useTime = 22;
					Item.useAnimation = 18;
					Item.noMelee = true;
					Item.noUseGraphic = true;
					Item.shoot = ModContent.ProjectileType<Tier500GreatswordBeam>();
					Item.shootSpeed = 20f;
					Item.knockBack = 7.5f;
					break;
			}
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
		{
			Vector2 normalized = velocity.SafeNormalize(Vector2.UnitX) * Item.shootSpeed;
			switch (_currentTier)
			{
				case 0:
					return false;
				case 100:
					Projectile.NewProjectile(source, position, normalized, ModContent.ProjectileType<Tier100Boomerang>(), damage, knockback, player.whoAmI);
					return false;
				case 200:
					Projectile.NewProjectile(source, position, normalized * 1.1f, ModContent.ProjectileType<Tier200Knife>(), damage, knockback, player.whoAmI);
					return false;
				case 300:
					Vector2 target300 = Main.MouseWorld;
					for (int i = 0; i < 3; i++)
					{
						Vector2 spawnPos = target300 + new Vector2(Main.rand.NextFloat(-200f, 200f), -700f - 60f * i);
						Vector2 fallVel = (target300 - spawnPos).SafeNormalize(Vector2.UnitY) * 24f;
						Projectile.NewProjectile(source, spawnPos, fallVel, ModContent.ProjectileType<Tier300Spear>(), damage, knockback, player.whoAmI, target300.X, target300.Y);
					}
					return false;
				case 400:
					Vector2 spawnPos400 = Main.MouseWorld;
					Projectile.NewProjectile(source, spawnPos400, Vector2.Zero, ModContent.ProjectileType<Tier400Scythe>(), damage, knockback, player.whoAmI, (spawnPos400 - player.Center).ToRotation());
					return false;
				case 500:
					for (int i = -1; i <= 1; i++)
					{
						Vector2 perturbed = normalized.RotatedBy(MathHelper.ToRadians(12f * i)) * 0.9f;
						Projectile.NewProjectile(source, position, perturbed, ModContent.ProjectileType<Tier500GreatswordBeam>(), damage, knockback, player.whoAmI, i);
					}
					return false;
			}

			return false;
		}
		public override void AddRecipes()
		{
			Recipe recipe = CreateRecipe();
			recipe.AddIngredient(ItemID.DirtBlock, 10);
			recipe.AddTile(TileID.WorkBenches);
			recipe.Register();
		}
	}
}
