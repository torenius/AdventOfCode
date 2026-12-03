using AOC.Common;

namespace AOC2026._03;

public class Day03B : Day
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
        foreach (var right in _forest.Where(r => r.Y >= tree.Y && r.X > tree.X && r.Value == '#'))
        {
            var xDiff = right.X - tree.X;
            var yDiff = right.Y - tree.Y;

            var bottomX = right.X - yDiff;
            var bottomY = right.Y + xDiff;
            
            var leftX = bottomX - xDiff;
            var leftY = bottomY - yDiff;
            
            if (_forest.TryGetGridData(bottomY, bottomX, out var down) && down.Value == '#' &&
                _forest.TryGetGridData(leftY, leftX, out var downRight) && downRight.Value == '#')
            {
                squareCount++;
            }
        }
        
        return squareCount;
    }
}