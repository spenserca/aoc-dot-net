using System.IO;

namespace AoC.UnitTests.AoC.Common;

public sealed class SkippableFact : FactAttribute
{
    public SkippableFact(string filepath)
    {
        if (!File.Exists(filepath))
            Skip = $"No file found at '{filepath}'. Skipping tests";
    }
}
