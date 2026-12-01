using System.Diagnostics;
using System.Reflection;

namespace AdventOfCode.Core;

public static class Runner
{
    public static void Run(string[] args)
    {
        var solutions = Assembly.GetEntryAssembly()!.GetTypes()
            .Where(t => typeof(ISolution).IsAssignableFrom(t) && t.IsClass && !t.IsAbstract)
            .Select(t => { var (year, day) = YearAndDayOf(t); return (Year: year, Day: day, Type: t); })
            .OrderBy(s => s.Year).ThenBy(s => s.Day)
            .ToList();

        if (solutions.Count == 0)
        {
            Console.WriteLine("No solutions found.");
            return;
        }

        var selected = args switch
        {
            ["all"] => solutions,
            [var year] => [.. solutions.Where(s => s.Year == int.Parse(year))],
            [var year, var day] => [.. solutions.Where(s => s.Year == int.Parse(year) && s.Day == int.Parse(day))],
            _ => [.. solutions.TakeLast(1)]
        };

        foreach (var (year, day, type) in selected)
        {
            RunDay(year, day, (ISolution)Activator.CreateInstance(type)!);
        }
    }

    private static (int Year, int Day) YearAndDayOf(Type type)
    {
        // Final two namespace parts
        var segments = type.Namespace?.Split('.').TakeLast(2).Select(s => s.TrimStart('_')).ToArray() ?? [];
        return segments.Length == 2 && int.TryParse(segments[0], out var year) && int.TryParse(segments[1], out var day)
            ? (year, day)
            : throw new InvalidOperationException($"{type.FullName} must be in a year/day folder, e.g. 2026/01.");
    }

    private static void RunDay(int year, int day, ISolution solution)
    {
        var inputPath = Path.Combine(AppContext.BaseDirectory, year.ToString(), day.ToString("00"), "input");
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"{year} Day {day:00}: no input file at {inputPath}");
            return;
        }

        var input = File.ReadAllText(inputPath);
        RunPart(year, day, 1, () => solution.Part1(input));
        RunPart(year, day, 2, () => solution.Part2(input));
    }

    private static void RunPart(int year, int day, int part, Func<object> solve)
    {
        var timer = Stopwatch.StartNew();
        var answer = solve();
        timer.Stop();
        Console.WriteLine($"{year} Day {day:00} Part {part}: {answer} ({timer.Elapsed.TotalMilliseconds:F1} ms)");
    }
}
