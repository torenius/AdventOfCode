using AOC.Common;

namespace AOC2026._11;

public class Day11A : Day
{
    protected override object Run()
    {
        var instructions = GetInputAsStringArray().Select(s => new Instruction(s)).ToList();

        long acc = 2026;
        foreach (var instruction in instructions)
        {
            acc = instruction.Process(acc);
        }

        return acc;
    }
    
    private class Instruction
    {
        public Instruction(string instruction)
        {
            var input = instruction.Split(' ');
            IsPlus = input[3] == "+";
            Number = IsPlus ? input[4].ToLong() : long.Parse(input[2]);

            if (input.Length > 5)
            {
                GreaterThan = input[7] == ">";
                GreaterThanValue = input[8].ToLong();
            }
        }
        
        public long Number { get; set; }
        public bool IsPlus { get; set; }
        public bool? GreaterThan { get; set; }
        public long? GreaterThanValue { get; set; }

        public long Process(long acc)
        {
            if (GreaterThan.HasValue)
            {
                if (GreaterThan.Value && acc < GreaterThanValue || !GreaterThan.Value && acc > GreaterThanValue)
                {
                    return acc;
                }
            }

            if (IsPlus)
            {
                return acc + Number;
            }

            return Number - acc;
        }
    }
}