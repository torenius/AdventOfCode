using AOC.Common;

namespace AOC2026._07;

public class Day07A : Day
{
    protected override object Run()
    {
        var input = GetInputAsStringArray();
        var instructions = input.Select(x => new Instruction(x)).ToList();

        var validInstructions = new List<Instruction>();
        foreach (var instruction in instructions)
        {
            if (instruction.RelatedTo.Length == 1)
            {
                var a = instructions.FirstOrDefault(i => i.Location == instruction.RelatedTo[0]);
                if (a is not null)
                {
                    validInstructions.Add(instruction);
                }
            }
            else if (instruction.RelatedTo.Length == 2)
            {
                var a = instructions.FirstOrDefault(i => i.Location == instruction.RelatedTo[0]);
                var b = instructions.FirstOrDefault(i => i.Location == instruction.RelatedTo[1]);
                if (a is not null && b is not null)
                {
                    validInstructions.Add(instruction);
                }
            }
            else
            {
                validInstructions.Add(instruction);
            }
        }
        
        Instruction? shovel = null;
        do
        {
            foreach (var instruction in validInstructions.Where(i => !i.IsCoordinatesKnown))
            {
                if (instruction.RelatedTo.Length == 1)
                {
                    var a = validInstructions.FirstOrDefault(i => i.Location == instruction.RelatedTo[0]);
                    if (a?.IsCoordinatesKnown == true)
                    {
                        instruction.X += a.X;
                        instruction.Y += a.Y;
                        instruction.IsCoordinatesKnown = true;
                    }
                }
                else
                {
                    var a = validInstructions.FirstOrDefault(i => i.Location == instruction.RelatedTo[0]);
                    if (a?.IsCoordinatesKnown == true)
                    {
                        var b = validInstructions.FirstOrDefault(i => i.Location == instruction.RelatedTo[1]);
                        if (b?.IsCoordinatesKnown == true)
                        {
                            instruction.X = (a.X + b.X) / 2;
                            instruction.Y = (a.Y + b.Y) / 2;
                            instruction.IsCoordinatesKnown = true;
                        }
                    }
                }
            }
            
            shovel = validInstructions.FirstOrDefault(i => i.IsShovel && i.IsCoordinatesKnown);
            
        } while(shovel == null);
            
        return $"{shovel.X},{shovel.Y}";
    }

    private class Instruction
    {
        public string Location { get; set; }
        public int X { get; set; }
        public int Y { get; set; }
        public string[] RelatedTo { get; set; } = [];
        public bool IsCoordinatesKnown { get; set; }
        public bool IsShovel => Location == "SHOVEL";

        public Instruction(string input)
        {
            var temp = input.Split(" ");
            Location = temp[0];

            if (temp[2] == "at")
            {
                var xy = temp[3].Split(",");
                X = int.Parse(xy[0]);
                Y = int.Parse(xy[1]);
                IsCoordinatesKnown = true;
            }
            else if (temp[2] == "between")
            {
                RelatedTo = [temp[3], temp[5]];
            }
            else
            {
                var xy = temp[2].Split(",");
                X = int.Parse(xy[0]);
                Y = int.Parse(xy[1]);

                RelatedTo = [temp[4]];
            }
        }
    }
}