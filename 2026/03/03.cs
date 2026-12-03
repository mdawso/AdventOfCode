using AdventOfCode.Core;

namespace AdventOfCode._2026._03;

internal class _03 : ISolution
{
    private static char[,] ToCharGrid(string[] lines, char fill = ' ')
    {
        int rows = lines.Length;
        int cols = rows == 0 ? 0 : lines.Max(l => l.Length);
        var grid = new char[rows, cols];

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                grid[r, c] = c < lines[r].Length ? lines[r][c] : fill;
            }
        }

        return grid;
    }

    private static char[,] LoadGrid() => ToCharGrid(File.ReadAllLines(Helpers.GetInputPath()));

    private static int CountSquares()
    {
        var grid = LoadGrid();
        int rows = grid.GetLength(0);
        int cols = grid.GetLength(1);
        var count = 0;

        for (int x = 0; x < rows; x++)
        {
            for (int y = 0; y < cols; y++)
            {
                if (grid[x, y] != '#')
                {
                    continue;
                }

                for (int d = 1; x + d < rows && y + d < cols; d++)
                {
                    if (grid[x + d, y] == '#' &&
                        grid[x, y + d] == '#' &&
                        grid[x + d, y + d] == '#')
                    {
                        count++;
                    }
                }
            }
        }

        return count;
    }

    private static int CountRotatedSquares()
    {
        var grid = LoadGrid();
        int rows = grid.GetLength(0);
        int cols = grid.GetLength(1);

        bool IsTree(int r, int c) => r >= 0 && r < rows && c >= 0 && c < cols && grid[r, c] == '#';

        var count = 0;

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                if (grid[r, c] != '#')
                {
                    continue;
                }

                for (int a = 1; a < rows; a++)
                {
                    for (int b = 0; b < cols; b++)
                    {
                        if (IsTree(r + a, c + b) &&
                            IsTree(r + a - b, c + b + a) &&
                            IsTree(r - b, c + a))
                        {
                            count++;
                        }
                    }
                }
            }
        }

        return count;
    }

    public object Part1(string input) => CountSquares();

    public object Part2(string input) => CountRotatedSquares();
}