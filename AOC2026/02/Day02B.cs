using AOC.Common;

namespace AOC2026._02;

public class Day02B : Day
{
    private const string Input = "roygbvroygbvroygbvroygbvroygbvroygbvroygbvroygbv";
    private List<ProgramOption> _groupedProgram = [];
    
    protected override object Run()
    {
        var program =  GetInputAsString().TrimEnd('\n');

        _groupedProgram = program.ToCharArray().GroupBy(x => x)
            .Select(x => new ProgramOption(x.Key, x.Count()))
            .ToList();

        var distance = 0;

        var inputIndex = 0;
        var newProgram = "";
        
        while (_groupedProgram.Any(gp => gp.Count > 0))
        {
            var max = 0;
            var nextIndex = 0;
            ProgramOption maxOption = null!;
            foreach (var po in _groupedProgram.Where(gp => gp.Count > 0))
            {
                var (newIndex, steps) = MaxSteps(inputIndex + 1, po.Instruction);
                if (steps > max)
                {
                    max = steps;
                    nextIndex = newIndex;
                    maxOption = po;
                }
            }

            distance += max;
            maxOption.Count--;
            newProgram += maxOption.Instruction;
            inputIndex = nextIndex;
        }

        PrintElapsedTime(newProgram);
        return distance;
    }

    private (int newIndex, int steps) MaxSteps(int inputIndex, char instruction)
    {
        var steps = 1;
        while (Input[inputIndex % Input.Length] != instruction)
        {
            inputIndex++;
            steps++;
        }
            
        return (inputIndex, steps);
    }

    private class ProgramOption(char instruction, int count)
    {
        public char Instruction { get; set; } = instruction;
        public int Count { get; set; } = count;
    }
}