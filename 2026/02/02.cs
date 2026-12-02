using AdventOfCode.Core;

namespace AdventOfCode._2026._02;

internal class _02 : ISolution
{

    private enum Waypoint 
    {
        r, o, y, g, b, v
    };

    private static IEnumerable<Waypoint> GetRobotPos()
    {
        var i = 0;
        while (true)
        {
            yield return (Waypoint)(i++ % 6);
        }
    }

private static List<Waypoint> GetTape() =>
        [.. File.ReadAllText(Helpers.GetInputPath())
            .Trim()
            .Select(c => Enum.Parse<Waypoint>(c.ToString()))];

    private static int Walk(IEnumerable<Waypoint> tape)
    {
        using var pos = GetRobotPos().GetEnumerator();
        pos.MoveNext(); // We start on r
        var count = 0;
        foreach (var inst in tape)
        {
            do
            {
                count++;
                pos.MoveNext();
            } while (pos.Current != inst);
        }

        return count;
    }

    public object Part1(string input) => Walk(GetTape());

    public object Part2(string input)
    {
        var buckets = GetTape()
            .CountBy(wp => wp)
            .ToDictionary();

        Waypoint[] order = [Waypoint.r, Waypoint.v, Waypoint.b, Waypoint.g, Waypoint.y, Waypoint.o];

        List<Waypoint> newTape =
            [.. order.SelectMany(wp => Enumerable.Repeat(wp, buckets.GetValueOrDefault(wp)))];

        return Walk(newTape);
    }
}
