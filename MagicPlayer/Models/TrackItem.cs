using System.IO;

namespace MagicPlayer.Models;

public sealed record TrackItem(string FilePath)
{
    public string Title => Path.GetFileNameWithoutExtension(FilePath);
}