using System.IO;
using System.IO.Compression;
using Sandbox;
using Sandbox.Mounting;

namespace CrystalTools.Base;


sealed class Content( GameMount mount )
{
    readonly BaseFileSystem files = mount.Files;
    public void Index( MountContext context, string fileList )
	{
		var whiteFileList = new WhiteFileList();
		whiteFileList.Index(files, fileList);
	}

}
