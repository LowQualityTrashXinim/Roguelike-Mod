using Roguelike.Common.Utils;
using System.Collections.Generic;
using System.Drawing;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Roguelike.Common.RoguelikeMode.ItemOverhaul.Accessories;
internal class Roguelike_ThePlan : GlobalItem {
	public override bool AppliesToEntity(Item entity, bool lateInstantiation) => entity.type == ItemID.ThePlan;
	public override void ModifyTooltips(Item item, List<TooltipLine> tooltips) {
		ModUtils.AddTooltip(ref tooltips, new(Mod, "", ModUtils.LocalizationText("RoguelikeRework", item.Name)));
	}
	public override void UpdateEquip(Item item, Player player) {
		player.GetModPlayer<Roguelike_ThePlan_ModPlayer>().ThePlan = true;
	}
}
public class Roguelike_ThePlan_ModPlayer : ModPlayer {
	public bool ThePlan = false;
	public override void Initialize() {
		Timer_1 = new Point(0, 0);
		Timer_2 = new Point(0, 0);
		ThePlan = false;
	}
	public override void ResetEffects() {
		ThePlan = false;
		Timer_1.X = ModUtils.CountDown(Timer_1.X);
		if (Timer_1.X <= 0) {
			Timer_1.Y = ModUtils.CountDown(Timer_1.Y);
		}
		Timer_2.X = ModUtils.CountDown(Timer_2.X);
		if (Timer_2.X <= 0) {
			Timer_2.Y = ModUtils.CountDown(Timer_2.Y);
		}
	}
	public Point Timer_1 = new Point(0, 0);
	public Point Timer_2 = new Point(0, 0);
	public override void UpdateEquips() {
		if (!ThePlan) {
			return;
		}
		if (Timer_1.X > 0) {
			Player.ModPlayerStats().Rapid_LifeRegen += 1;
		}
		if (Timer_2.X > 0) {
			Player.ModPlayerStats().TakenDamage -= .6f;
		}
		if (!Player.IsHealthAbovePercentage(.5f) && Timer_1.Y <= 0) {
			Timer_1.X = ModUtils.ToSecond(5);
			Timer_1.Y = ModUtils.ToSecond(30);
		}
		if (!Player.IsHealthAbovePercentage(.2f) && Timer_2.Y <= 0) {
			Timer_2.X = ModUtils.ToSecond(15);
			Timer_2.Y = ModUtils.ToSecond(30);
		}
	}
}
