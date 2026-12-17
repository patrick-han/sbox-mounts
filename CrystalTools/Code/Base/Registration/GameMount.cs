using Sandbox;
using Sandbox.Mounting;
using System.Threading.Tasks;

namespace CrystalTools.Base;

abstract partial class GameMount : BaseGameMount
{
	/// <inheritdoc/>
	public abstract override long? SteamAppId { get; }

	protected BaseFileSystem Files { get; private set; }

    protected override void Initialize( InitializeContext context )
    {
        if ( SteamAppId is not long appId || !context.IsAppInstalled( appId ) )
            return;

        Files = context.GetFileSystem( appId );
        IsInstalled = Files is not null;
    }

    protected override Task Mount( MountContext context )
    {
        IsMounted = true;
        return Task.CompletedTask;
    }
}
