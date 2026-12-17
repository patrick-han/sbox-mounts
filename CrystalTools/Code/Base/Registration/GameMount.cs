using Sandbox;
using Sandbox.Mounting;
using System.Threading.Tasks;

namespace CrystalTools.Base;

abstract partial class GameMount : BaseGameMount
{
	public abstract override long? SteamAppId { get; }

    /// <summary>
	/// https://lr-research-team.github.io/wiki/file-formats/archive-formats/white-bin/
    /// File list file, relative to the game's installation
	/// </summary>
	protected abstract string ContentPath { get; }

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
		content.Index( context, ContentPath );
		IsMounted = true;
		return Task.CompletedTask;
    }
}
