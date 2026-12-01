using System.Runtime.CompilerServices;

namespace AdventOfCode.Core;

public static class Helpers
{
    public static string GetInputPath([CallerFilePath] string sourceFile = "")
    {
        var dir = Path.GetDirectoryName(sourceFile)!;
        return Path.Combine(dir, "input");
    }

    public static string[] Lines(this string input) =>
        input.ReplaceLineEndings("\n").TrimEnd('\n').Split('\n');
}
