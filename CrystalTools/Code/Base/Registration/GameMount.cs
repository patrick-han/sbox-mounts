using Sandbox;
using Sandbox.Mounting;
using System.Threading.Tasks;

namespace CrystalTools.Base;

public readonly record struct ContentArchivePair(string FileList, string Archive);

abstract partial class GameMount : BaseGameMount
{
	public abstract override long? SteamAppId { get; }

    /// <summary>
	/// https://lr-research-team.github.io/wiki/file-formats/archive-formats/white-bin/
    /// File list file and its corresponding archive, relative to the game installation
	/// </summary>
    protected abstract ContentArchivePair[] ContentArchivePairs { get; }

	internal BaseFileSystem Files { get; private set; }
	Content content;

    protected override void Initialize( InitializeContext context )
    {
        if ( SteamAppId is not long appId || !context.IsAppInstalled( appId ) )
            return;

        Files = context.GetFileSystem( appId );
        IsInstalled = Files is not null;
    }

    protected override Task Mount( MountContext context )
    {
        content = new Content( this );
        foreach (var pair in ContentArchivePairs)
        {
            content.Index(context, pair.FileList);
        }
		IsMounted = true;
		return Task.CompletedTask;
    }
}
