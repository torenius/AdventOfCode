using System.Net.Http.Headers;
using AOC.Common;

namespace AOC2026._09;

public class Day09A : Day
{
    protected override object Run()
    {
        var grid = GetInputAsCharGrid();

        while (TryToAddConnection(grid) != 0);
        
        grid.Print();

        return CalculatePrintTime(grid);
    }

    private static int TryToAddConnection(Grid<char> grid)
    {
        var added = 0;
        foreach (var dot in grid.Where(g => g.Value == '.'))
        {
            var left = Get(grid, dot.Y, dot.X - 1);
            var right = Get(grid, dot.Y, dot.X + 1);
            var top = Get(grid, dot.Y - 1, dot.X);
            var bottom = Get(grid, dot.Y + 1, dot.X);

            if ((left is '#' or '7' or 'J' or '|' && top is '#' or 'J' or 'L' or '-') ||
                (right is 'J' or '7' or '-' && bottom is 'J' or 'L' or '|'))
            {
                dot.Value = 'F';
                added++;
            }
            else if ((right is '#' or 'L' or 'F' or '|' && top is '#' or 'J' or 'L' or '-') ||
                     (left is 'F' or 'L' or '-' && bottom is '|' or 'J' or 'L'))
            {
                dot.Value = '7';
                added++;
            }
            else if ((left is '#' or '7' or 'J' or '|' && bottom is '#' or '7' or 'F' or '-') ||
                     top is '|' or '7' or 'F' && right is 'J' or '-' or '7')
            {
                dot.Value = 'L';
                added++;
            }
            else if ((right is '#' or 'L' or 'F' or '|' && bottom is '#' or '7' or 'F' or '-') ||
                     (left is 'L' or 'F' or '-' && top is '|' or '7' or 'F'))
            {
                dot.Value = 'J';
                added++;
            }
            else if ((left is '-' or 'F' or 'L' && right is '-' or '7' or 'J') ||
                     (top is '#' or 'L' or 'J' or '-' && bottom is '#' or 'F' or '7' or '-'))
            {
                dot.Value = '-';
                added++;
            }
            else if ((top is '|' or 'F' or '7' && bottom is '|' or 'L' or 'J') ||
                     left is '#' or '7' or 'J' or '|' && right is '#' or 'F' or 'L' or '|')
            {
                dot.Value = '|';
                added++;
            }
        }

        return added;
    }

    private static char Get(Grid<char> grid, int y, int x)
    {
        return grid.TryGetGridData(y, x, out var value) ? value.Value : '#';
    }

    private static long CalculatePrintTime(Grid<char> grid)
    {
        long sum = 0;
        foreach (var tile in grid.Where(g => g.Value != '.'))
        {
            var position = 1 + tile.Y + tile.X * 1000;
            var cost = tile.Value switch
            {
                '|' => 2,
                '-' => 3,
                'F' => 5,
                '7' => 7,
                'L' => 11,
                'J' => 13,
                _ => 0
            };
            
            sum += (position * cost);
        }

        return sum;
    }
}