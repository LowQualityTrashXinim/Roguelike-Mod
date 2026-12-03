using Roguelike.Common.Systems;
using Roguelike.Common.Utils;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Roguelike.Common.Command;
//Remember to do "/" before typing any of the command
public enum Command_ActionType : byte {
	None,
	Get,
	Set,
}
public abstract class RoguelikeCommand : ModCommand {
	public sealed override string Command => $"SET:{Activate_Line}=";
	public virtual string Activate_Line => "";
	public virtual Command_ActionType Action_Type => Command_ActionType.None;
	public override CommandType Type => CommandType.Chat;
}
public class Roguelike_Set_WorldProgression : RoguelikeCommand {
	public override string Activate_Line => "WrldPrg";
	public override void Action(CommandCaller caller, string input, string[] args) {
		if (!caller.Player.IsDebugPlayer()) {
			Main.NewText("Caller is not a admin privilage or debug player");
			return;
		}
		if (args.Length < 1) {
			Main.NewText("There need to be a parameter here");
			return;
		}
		if (int.TryParse(args[0], out int number)) {
			UniversalSystem sys = ModContent.GetInstance<UniversalSystem>();
			sys.Count_BossKill = number;
		}
		else {
			Main.NewText("Parameter only accept number");
		}
	}
}
public class Roguelike_Set_BossProgression : RoguelikeCommand {
	public override string Activate_Line => "BossPrg";
	public override void Action(CommandCaller caller, string input, string[] args) {
		if (!caller.Player.IsDebugPlayer()) {
			Main.NewText("Caller is not a admin privilage or debug player");
			return;
		}
		if (args.Length < 1) {
			Main.NewText("There need to be a parameter here");
			return;
		}
		if (int.TryParse(args[0], out int number)) {
			UniversalSystem sys = ModContent.GetInstance<UniversalSystem>();
			sys.ListOfBossKilled.Clear();
			for (int i = 0; i < number; i++) {
				//Add filter enemy cause we actually don't know what boss player killed or want
				sys.ListOfBossKilled.Add(NPCID.BlueSlime);
			}
		}
		else {
			Main.NewText("Parameter only accept number");
		}
	}
}
public class Roguelike_Test_Cmd : RoguelikeCommand {
	public override string Activate_Line => "hw";
	public override void Action(CommandCaller caller, string input, string[] args) {
		Main.NewText("Hello world");
	}
}
