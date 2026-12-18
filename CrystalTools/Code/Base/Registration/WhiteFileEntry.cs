namespace CrystalTools.Base;

internal readonly record struct WhiteFileEntry(
	string Path,
	long ArchiveOffset,
	uint StoredSize,
	uint UncompressedSize,
	uint FileCode
);
