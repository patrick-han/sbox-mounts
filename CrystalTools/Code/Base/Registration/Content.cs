using Sandbox;
using Sandbox.Mounting;

namespace CrystalTools.Base;


sealed class Content( GameMount mount )
{
    readonly BaseFileSystem files = mount.Files;
    public void Index( MountContext context, string path)
	{
		using var stream = files.OpenRead( path );
		var header = new byte[12];
		stream.ReadExactly( header );

		uint chunkInfoOffset = System.BitConverter.ToUInt32( header, 0 );
		uint chunkDataOffset = System.BitConverter.ToUInt32( header, 4 );
		uint fileCount = System.BitConverter.ToUInt32( header, 8 );

    	Log.Info( $"FFXIII filelist contains {fileCount} entries" );
	}

}
