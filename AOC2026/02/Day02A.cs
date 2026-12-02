using AOC.Common;

namespace AOC2026._02;

public class Day02A : Day
{
    protected override object Run()
    {
        var program =  GetInputAsString().TrimEnd('\n');
        const string input = "roygbvroygbvroygbvroygbvroygbvroygbvroygbvroygbv";

        var inputIndex = 0;
        foreach (var p in program)
        {
            while (input[inputIndex % input.Length] != p)
            {
                inputIndex++;
            }
            
            inputIndex++;
        }

        return inputIndex - 1;
    }
}