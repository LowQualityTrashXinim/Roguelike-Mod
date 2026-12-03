using Microsoft.Xna.Framework;
using Roguelike.Common.Utils;
using Roguelike.Texture;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace Roguelike.Contents.Items.Weapon.UnfinishedItem;
internal class UnendingMelody : SynergyModItem {
	public override string Texture => ModTexture.MissingTexture_Default;
	public override void SetDefaults() {
		Item.Set_InfoItem();
	}
	public override void SynergyShoot(Player player, PlayerSynergyItemHandle modplayer, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback, out bool CanShootItem) {
		base.SynergyShoot(player, modplayer, source, position, velocity, type, damage, knockback, out CanShootItem);
	}
}
public class UnendingMelody_ModPlayer : ModPlayer {
	public override void ResetEffects() {
		base.ResetEffects();
	}
	public override void UpdateEquips() {
		base.UpdateEquips();
	}
}
public class UnendingMelody_ModProjectile : ModProjectile {
	public override string Texture => ModTexture.MissingTexture_Default;
	public override void SetDefaults() {
		base.SetDefaults();
	}
}
