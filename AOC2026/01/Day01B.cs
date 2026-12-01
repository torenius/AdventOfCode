using AOC.Common;

namespace AOC2026._01;

public class Day01B : Day
{
    protected override object Run()
    {
        var input = GetInputAsStringArray();

        var group = input.Select(int.Parse).GroupBy(x => x).Select(x => new
            {
                x,
                count = x.Count()
            })
            .OrderBy(x => x.count)
            .ToList();

        var top3 = group.Take(3).ToList();

        long sum = 1;
        foreach (var top in top3)
        {
            sum *= top.x.Key;
        }
        
        return sum;
    }
}