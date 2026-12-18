using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using Sandbox;
using Sandbox.Mounting;

namespace CrystalTools.Base;


sealed class Content( GameMount mount )
{
	readonly BaseFileSystem files = mount.Files;
	readonly List<(string ArchivePath, WhiteFileList FileList)> archives = [];

	public void Index( MountContext context, ContentArchivePair pair )
	{
		var fileList = new WhiteFileList();
		fileList.Index( files, pair.FileList );
		archives.Add( (pair.Archive, fileList) );
	}

	public byte[] Read( string path )
	{
		foreach ( var (archivePath, fileList) in archives )
			if ( fileList.TryGetEntry( path, out var entry ) )
				return ReadEntry( archivePath, entry );

		return null;
	}

	byte[] ReadEntry( string archivePath, WhiteFileEntry entry )
	{
		using var stream = files.OpenRead( archivePath );
		if ( entry.ArchiveOffset < 0 || entry.ArchiveOffset > stream.Length || entry.StoredSize > stream.Length - entry.ArchiveOffset )
			throw new InvalidDataException( $"File {entry.Path} extends beyond {archivePath}" );

		stream.Position = entry.ArchiveOffset;
		var stored = new byte[checked((int)entry.StoredSize)];
		stream.ReadExactly( stored );

		bool isZlib = stored.Length >= 6 // is there space for the 2 byte header and checksum
			&& (stored[0] & 0x0f) == 8 // zlib says the compression method is DEFLATE
			&& (stored[0] >> 4) <= 7 // the declared window size is valid
			&& (((stored[0] << 8) | stored[1]) % 31) == 0; // zlib’s header integrity check passes.
		if ( !isZlib )
		{
			if ( entry.StoredSize != entry.UncompressedSize )
				throw new InvalidDataException( $"File {entry.Path} has an unknown compression format" );
			return stored;
		}

		var unpacked = new byte[checked((int)entry.UncompressedSize)];
		using var source = new MemoryStream( stored, 2, stored.Length - 6, writable: false );
		using var deflate = new DeflateStream( source, CompressionMode.Decompress );
		deflate.ReadExactly( unpacked );
		if ( deflate.ReadByte() != -1 )
			throw new InvalidDataException( $"File {entry.Path} exceeds its indexed size" );
		return unpacked;
	}
}
