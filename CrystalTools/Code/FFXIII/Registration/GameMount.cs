namespace CrystalTools.FFXIII;

sealed partial class GameMount : Base.GameMount
{
	public override string Ident => "ffxiii";
	public override string Title => "Final Fantasy XIII";
	public override long? SteamAppId => 292120;
	protected override string ContentPath => "white_data/sys/filelist_scru.win32.bin"; // english is scru, jp is scrc
}
