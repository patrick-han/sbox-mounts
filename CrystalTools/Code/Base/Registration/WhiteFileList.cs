using System.IO;
using System.IO.Compression;
using Sandbox;
using Sandbox.Mounting;
using System.Collections.Generic;
namespace CrystalTools.Base;


sealed class WhiteFileList()
{
    private static byte[] ReadAndDecompressChunk( System.IO.Stream stream, ushort chunkIndex, uint chunkInfoOffset, uint chunkDataOffset, uint compressedSize, uint uncompressedSize )
    {
        var compressedBytes = new byte[checked((int)compressedSize)];
        stream.ReadExactly( compressedBytes );
        var decompressedBytes = new byte[checked((int)uncompressedSize)];
        using var source = new MemoryStream(compressedBytes, 2, compressedBytes.Length - 6, writable: false ); // 2 skips zlib header, -6 excludes header + 4 byte checksum
        using var deflate = new DeflateStream( source, CompressionMode.Decompress );
        deflate.ReadExactly( decompressedBytes );
        return decompressedBytes;
    }

    public void Index( BaseFileSystem files, string path )
    {
        using var stream = files.OpenRead( path );
		var header = new byte[12];
		stream.ReadExactly( header );
        uint chunkInfoOffset = System.BitConverter.ToUInt32( header, 0 );
		uint chunkDataOffset = System.BitConverter.ToUInt32( header, 4 );
		uint fileCount = System.BitConverter.ToUInt32( header, 8 );

        Log.Info( $"CrystalTools filelist {path} contains {fileCount} entries" );

        var chunks = new Dictionary<ushort, byte[]>(); // cache decompresed chunks by chunk index

        // first entry comes immediately after the header
        for (int i = 0; i < checked((int)fileCount); i++)
        {
            stream.Position = 12L + i * 8L; // Header is 12 bytes; each entry is 8.
            var entry = new byte[8];
            stream.ReadExactly( entry );
            uint fileCode = System.BitConverter.ToUInt32( entry, 0 ); // file type/category/group/etc.
            ushort chunkIndex = System.BitConverter.ToUInt16( entry, 4 ); // chunk number in which the file info string is stored
            ushort stringOffset = System.BitConverter.ToUInt16( entry, 6 ); // position of the file info string in the chunk, the chunk contains multiple file path strings

            // Log.Info( $"First entry: code={fileCode:X8}, chunk={chunkIndex}, position={stringOffset}" );

            // seek to the chunk info section
            stream.Position = (long)chunkInfoOffset + chunkIndex * 12L; // each chunk info record is 12 bytes
            var chunkInfo = new byte[12];
            stream.ReadExactly( chunkInfo );
            uint uncompressedSize = System.BitConverter.ToUInt32( chunkInfo, 0 );
            uint compressedSize   = System.BitConverter.ToUInt32( chunkInfo, 4 );
            uint relativeOffset   = System.BitConverter.ToUInt32( chunkInfo, 8 ); // position relative to the chunk data start offset

            stream.Position = (long)chunkDataOffset + relativeOffset; // compressed bytes of the file path string chunk starts here, can contain multiple file path strings

            if (!chunks.TryGetValue(chunkIndex, out var decompressedBytes))
            {
                decompressedBytes = ReadAndDecompressChunk( stream, chunkIndex, chunkInfoOffset, chunkDataOffset, compressedSize, uncompressedSize );
                chunks.Add( chunkIndex, decompressedBytes );
            }

            int start = stringOffset;
            int end = System.Array.IndexOf( decompressedBytes, (byte)0, start ); // find the first null byte at or after start.
            string info = System.Text.Encoding.UTF8.GetString(decompressedBytes, start, end - start );
            Log.Info( $"File info: {info}" );
        }
        
    }
}