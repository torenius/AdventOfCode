using AOC.Common;

namespace AOC2026._10;

public class Day10A : Day
{
    protected override object Run()
    {
        var input = GetInputAsStringArray();
        
        List<Grid<char>> regions = [];
        List<string> current = [];
        foreach (var row in input)
        {
            if (row == "")
            {
                var region = current.ToCharArray();
                regions.Add(new Grid<char>(region));
                current = [];
            }
            else
            {
                current.Add(row);
            }
        }
        
        var lastRegion = current.ToCharArray();
        regions.Add(new Grid<char>(lastRegion));

        long numberOfMoves = 1;
        foreach (var region in regions)
        {
            var moves = CalculatedMoves(region);
            PrintElapsedTime(moves);
            Console.WriteLine();
            numberOfMoves *= moves;
        }
        
        return numberOfMoves;
    }

    private static int CalculatedMoves(Grid<char> region)
    {
        List<(GridData<char> Node, int Cost)> all = [];
        var moves = 0;
        var from = 1;
        
        for (var x = 2; x < region.MaxX; x++)
        {
            if (region.GetColumn(x).All(r => r.Value == '#'))
            {
                var box = region.Where(r => r.X >= from && r.X < x && r.Value != '#').ToList();
                var shortestPath = GetShortestPath(box, (neighbour) => GetNeighbours(neighbour, region));
                all.AddRange(shortestPath);
                moves += shortestPath.Count - 1; // Dont count start position
                from = x;
            }
        }

        var temp = all.Select(a => a.Node).ToList();
        region.Print(temp, ConsoleColor.DarkRed);
        
        return moves;
    }

    private static List<(GridData<char> Node, int Cost)> GetShortestPath(List<GridData<char>> region, Func<GridData<char>, IEnumerable<(GridData<char> Neighbour, int Cost)>> neighbourWithCost)
    {
        var start = region.First(r => r.Value == '@');
        var end = region.First(r => r.Value == 'S');

        var shortestPath = Dijkstra.GetShortestPath(start, end, region, neighbourWithCost);
        return shortestPath;
    }

    private static IEnumerable<(GridData<char> Neighbour, int Cost)> GetNeighbours(GridData<char> gridData, Grid<char> grid)
    {
        return grid.GetOrthogonalData(gridData).Where(g => g.Value != '#').Select(g => (g, 1));
    }
}