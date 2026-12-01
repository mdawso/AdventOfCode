using AdventOfCode.Core;

namespace AdventOfCode._2026._01;

internal class _01 : ISolution
{
    private static List<int> LinesToNums(string input) =>
        [.. input.Lines().Select(int.Parse)];

    private static List<int> GetTop(List<int> numbers, int count) =>
        [.. numbers
            .GroupBy(i => i)
            .OrderByDescending(grp => grp.Count())
            .Select(grp => grp.Key)
            .Take(count)];

    private static List<int> GetBottom(List<int> numbers, int count) =>
        [.. numbers
            .GroupBy(i => i)
            .OrderBy(grp => grp.Count())
            .Select(grp => grp.Key)
            .Take(count)];

    private static int Prod(List<int> nums) =>
        nums.Aggregate(1, (acc, n) => acc * n);

    public object Part1(string input) => Prod(GetTop(LinesToNums(input), 3));

    public object Part2(string input) => Prod(GetBottom(LinesToNums(input), 3));
}
