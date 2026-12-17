namespace CrystalTools.FFXIII;

sealed partial class GameMount : Base.GameMount
{
	public override string Ident => "ffxiii";
	public override string Title => "Final Fantasy XIII";
	public override long? SteamAppId => 292120;
	// protected override string ContentPath => "game/citadel/pak01_dir.vpk";

	// internal override bool IncludeMap( string name ) => name != "start";

	// protected override string ResolveMapEntity( string name ) => name switch
	// {
	// 	"info_team_spawn" => "info_player_start",
	// 	"citadel_prop_dynamic" => "prop_dynamic",
	// 	_ => name
	// };
}
