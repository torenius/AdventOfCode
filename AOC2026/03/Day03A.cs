using AOC.Common;

namespace AOC2026._03;

public class Day03A : Day
{
    private Grid<char> _forest = null!;
    protected override object Run()
    {
        _forest = GetInputAsCharGrid();

        var squarSum = 0;
        foreach (var tree in _forest.Where(i => i.Value == '#'))
        {
            squarSum += SquareCont(tree);
        }
        
        return squarSum;
    }

    private int SquareCont(GridData<char> tree)
    {
        var squareCount = 0;
        foreach (var right in _forest.GetRow(tree.Y).Where(r => r.X > tree.X && r.Value == '#'))
        {
            var xDiff =  right.X - tree.X;
            if (_forest.TryGetGridData(tree.Y + xDiff, tree.X, out var down) && down.Value == '#' &&
                _forest.TryGetGridData(tree.Y + xDiff, tree.X + xDiff, out var downRight) && downRight.Value == '#')
            {
                squareCount++;
            }
        }
        
        return squareCount;
    }
}