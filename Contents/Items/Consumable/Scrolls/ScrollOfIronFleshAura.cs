using Microsoft.Xna.Framework;
using Roguelike.Common.Utils;
using Terraria;
using Terraria.ModLoader;

namespace Roguelike.Contents.Items.Consumable.Scrolls;
internal class ScrollOfIronFleshAura : ModItem {
	public override string Texture => ModUtils.GetTheSameTextureAs<ScrollOfLifeStealAura>("Scroll");
	public override void SetStaticDefaults() {
		ModItemLib.LootboxPotion.Add(Item);
		DataStorer.AddContext("Scroll_Aura_IronFlesh", new(300, Vector2.Zero, false, Color.Red));
	}
	public override void SetDefaults() {
		Item.Item_DefaultToConsume(32, 32);
	}
	public override bool? UseItem(Player player) {
		if (player.ItemAnimationJustStarted) {
			player.GetModPlayer<Aura_IronFlesh_ModPlayer>().Aura_Duration = ModUtils.ToMinute(2);
			player.GetModPlayer<Aura_IronFlesh_ModPlayer>().Aura_Position = player.Center;
			player.GetModPlayer<Aura_IronFlesh_ModPlayer>().DamageTaken = 0;
		}
		return true;
	}
}
public class Aura_IronFlesh_ModPlayer : ModPlayer {
	public int Aura_Duration = 0;
	public Vector2 Aura_Position = Vector2.Zero;
	public int DamageTaken = 0;
	public override void ResetEffects() {
		if (Aura_Duration > 0) {
			if (Aura_Duration != 1) {
				DataStorer.ActivateContext(Aura_Position, "Scroll_Aura_IronFlesh");
			}
			else {
				DataStorer.DeActivateContext("Scroll_Aura_IronFlesh");
			}
			Aura_Duration = ModUtils.CountDown(Aura_Duration);
		}
	}
	public override void UpdateEquips() {
		if (Aura_Position.IsCloseToPosition(Player.Center, 300f)) {
			Player.ModPlayerStats().TakenDamage -= .5f;
		}
	}
	public override void OnHurt(Player.HurtInfo info) {
		DamageTaken += info.Damage;
		if (DamageTaken > 10000) {
			Aura_Duration = 0;
			DamageTaken = 0;
		}
	}
}
