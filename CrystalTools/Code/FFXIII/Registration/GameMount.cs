namespace CrystalTools.FFXIII;

using CrystalTools.Base;
sealed partial class GameMount : Base.GameMount
{
	public override string Ident => "ffxiii";
	public override string Title => "Final Fantasy XIII";
	public override long? SteamAppId => 292120;
    protected override ContentArchivePair[] ContentArchivePairs =>
    [
        new("white_data/sys/filelist_scru.win32.bin", "white_data/sys/white_scru.win32.bin"),
        new("white_data/sys/filelistu.win32.bin", "white_data/sys/white_imgu.win32.bin")
    ];

    // (JP)
    // filelistc.win32.bin	    Index for white_imgc.win32.bin
    // white_imgc.win32.bin	    Main data archive
    // filelist_scrc.win32.bin	Index for white_scrc.win32.bin
    // white_scrc.win32.bin	    Script archive; includes character models

    // (EN)
    // filelistu.win32.bin	    Index for white_imgu.win32.bin
    // white_imgu.win32.bin	    Main data archive
    // filelist_scru.win32.bin	Index for white_scru.win32.bin
    // white_scru.win32.bin	    Script archive; includes character models

    // white_scrc.win32.sdat	Companion file; its purpose is unclear
    // white_scru.win32.sdat	Companion file; its purpose is unclear
    }
