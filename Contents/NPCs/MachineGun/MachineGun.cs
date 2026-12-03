using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Roguelike.Common.Utils;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace Roguelike.Contents.NPCs.MachineGun;
internal class MachineGun : ModNPC {
	public override string Texture => ModUtils.GetTheSameTextureAs<MachineGun>("MachineGunHead");
	public override void SetDefaults() {
		NPC.width = 74;
		NPC.height = 74;
		NPC.noTileCollide = false;
		NPC.friendly = false;
		NPC.lifeMax = 2000;
		NPC.damage = 30;
		NPC.defense = 50;
		NPC.lavaImmune = true;
		NPC.trapImmune = true;
		NPC.knockBackResist = 0;
		NPC.HitSound = SoundID.NPCHit4;
	}
	public override void AI() {
		NPC.TargetClosest();
		if (NPC.target < 0 || NPC.target >= Main.maxPlayers) {
			return;
		}
		Player player = Main.player[NPC.target];
		if (player.dead || !player.active) {
			return;
		}
		if (NPC.Center.Y - player.Center.Y > 500) {
			NPC.velocity.X = 0;
			return;
		}
		if (player.Center.IsCloseToPosition(NPC.Center, 300)) {
			NPC.velocity.X = 0;
		}
		else {
			NPC.velocity = Vector2.UnitX * ModUtils.DirectionFromEntityAToEntityB(NPC.Center.X, player.Center.X);
		}
		if (NPC.HasBuff(BuffID.Electrified)) {
			if (Main.rand.NextBool()) {
				NPC.ai[0] = 0;
			}
		}
		if (player.Center.IsCloseToPosition(NPC.Center, 500)) {
			Vector2 distance = player.Center - NPC.Center;
			float rotationTowardPlayer = distance.ToRotation();
			Vector2 rotationPos = NPC.rotation.ToRotationVector2();

			if (rotationTowardPlayer.ToRotationVector2().IsCloseToPosition(rotationPos, .1f)) {
				if (++NPC.ai[1] < 10) {
					NPC.rotation = NPC.rotation.AngleTowards(rotationTowardPlayer, MathHelper.ToRadians(1));
				}
				if (++NPC.ai[0] >= 4) {
					NPC.ai[0] = 0;
					Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, rotationPos.Vector2RotateByRandom(20) * 9, ProjectileID.BulletSnowman, NPC.damage, 1f);
				}
			}
			else {
				NPC.ai[1] = 0;
				NPC.rotation = NPC.rotation.AngleTowards(rotationTowardPlayer, MathHelper.ToRadians(1));
			}
			if (rotationPos.X <= 0) {
				NPC.direction = -1;
			}
			else {
				NPC.direction = 1;
			}
		}
	}
	public override void PostAI() {
		if (++NPC.localAI[0] >= 8) {
			NPC.localAI[0] = 0;
			Vector2 rotationPos = NPC.rotation.ToRotationVector2();
			float healthPercentage = NPC.GetLifePercent();
			float dustAmount = 10 * (1 - healthPercentage);
			for (int i = 0; i < 4; i++) {
				Dust dust = Dust.NewDustDirect(NPC.Center.PositionOFFSET(rotationPos, -37), 0, 0, DustID.Smoke);
				dust.noGravity = true;
				dust.velocity = -Vector2.UnitY.Vector2RotateByRandom(20) * Main.rand.NextFloat(1.25f, 7.1f);
				dust.scale = 1 + Main.rand.NextFloat(.2f, 2.1f);
			}
			for (int i = 0; i < 2 + dustAmount; i++) {
				Dust dust = Dust.NewDustDirect(NPC.Center.PositionOFFSET(rotationPos, -37), 0, 0, DustID.Torch);
				dust.noGravity = true;
				dust.velocity = -Vector2.UnitY.Vector2RotateByRandom(20) * Main.rand.NextFloat(5.25f, 7.1f) * 2 * (1 - NPC.GetLifePercent());
				dust.scale = Main.rand.NextFloat(.2f, .5f) + 2 * (1 - NPC.GetLifePercent());
			}
		}
	}
	public override void ModifyHitByItem(Player player, Item item, ref NPC.HitModifiers modifiers) {
		if (NPC.HasBuff(BuffID.Electrified)) {
			modifiers.SourceDamage += .2f;
		}
	}
	public override void ModifyHitByProjectile(Projectile projectile, ref NPC.HitModifiers modifiers) {
		if (NPC.HasBuff(BuffID.Electrified)) {
			modifiers.SourceDamage += .2f;
		}
	}
	public override void OnKill() {
		for (int i = 0; i < 50; i++) {
			Dust smoke = Dust.NewDustDirect(NPC.Center, 0, 0, DustID.Smoke);
			smoke.velocity = Main.rand.NextVector2Circular(20, 2);
			smoke.scale = Main.rand.NextFloat(1, 3f);
			smoke.noGravity = true;

			Dust spark = Dust.NewDustDirect(NPC.Center, 0, 0, DustID.Torch);
			spark.velocity = Main.rand.NextVector2Circular(20, 2);
			spark.scale = Main.rand.NextFloat(1, 3f);
			spark.noGravity = true;
		}
		for (int i = 0; i < 100; i++) {
			Dust smoke = Dust.NewDustDirect(NPC.Center, 0, 0, DustID.Smoke);
			smoke.velocity = -Vector2.UnitY.Vector2RotateByRandom(30) * Main.rand.NextFloat(25) + Main.rand.NextVector2CircularEdge(5, 5);
			smoke.scale = Main.rand.NextFloat(1, 3f);
			smoke.noGravity = true;


			Dust spark = Dust.NewDustDirect(NPC.Center, 0, 0, DustID.Torch);
			spark.velocity = -Vector2.UnitY.Vector2RotateByRandom(30) * Main.rand.NextFloat(25) + Main.rand.NextVector2CircularEdge(5, 5);
			spark.scale = Main.rand.NextFloat(1, 3f);
			spark.noGravity = true;
		}

		SoundEngine.PlaySound(SoundID.Item14 with { Pitch = -1, PitchVariance = .2f }, NPC.Center);
	}
	public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
		Texture2D head = ModContent.Request<Texture2D>(ModUtils.GetTheSameTextureAs<MachineGun>("MachineGunHead")).Value;
		Texture2D leg = ModContent.Request<Texture2D>(ModUtils.GetTheSameTextureAs<MachineGun>("MachineGunLeg")).Value;

		Vector2 Head_origin = head.Size() * .5f;
		Vector2 Leg_origin = leg.Size() * .5f;

		Vector2 uniform_drawpos = NPC.Center - screenPos + Leg_origin with { X = 0, Y = (Head_origin.Y + Leg_origin.Y - 10) * NPC.scale };

		Vector2 Head_drawpos = uniform_drawpos - Head_origin with { X = 0, Y = (Head_origin.Y + Leg_origin.Y - 5) * NPC.scale };
		Vector2 Leg_drawpos = uniform_drawpos;

		SpriteEffects head_sprite_direction = NPC.direction == 1 ? SpriteEffects.None : SpriteEffects.FlipVertically;

		spriteBatch.Draw(leg, Leg_drawpos, null, drawColor, 0, Leg_origin, NPC.scale, SpriteEffects.None, 0);
		spriteBatch.Draw(head, Head_drawpos, null, drawColor, NPC.rotation, Head_origin, NPC.scale, head_sprite_direction, 0);
		return false;
	}
}
