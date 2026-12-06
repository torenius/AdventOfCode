using AOC.Common;

namespace AOC2026._05;

public class Day05A : Day
{
    protected override object Run()
    {
        var input = GetInputAsString().Split(" ");

        List<Func<int, int>> buttons = [];
        foreach (var i in input)
        {
            var button = i.Replace("[", "").Replace("]", "");
            if (button == "oct")
            {
                buttons.Add(Octal);
            }
            else if (button == "bksp")
            {
                buttons.Add(Bksp);
            }
            else if (button.Contains('*'))
            {
                button = button.Replace("*", "");
                var number = int.Parse(button);
                buttons.Add((numbers) => Multiply(numbers, number));
            }
            else if (button.Contains('/'))
            {
                button = button.Replace("/", "");
                var number = int.Parse(button);
                buttons.Add((numbers) => Divide(numbers, number));
            }
            else if (button.Contains('>'))
            {
                var ab = button.Split("->");
                var a = int.Parse(ab[0]);
                var b = int.Parse(ab[1]);
                buttons.Add((numbers) => Replace(numbers, a, b));
            }
            else
            {
                var number = int.Parse(button);
                buttons.Add((numbers) => Append(numbers, number));
            }
        }

        var numbers = new HashSet<int>();
        
        for (var a = 0; a < buttons.Count; a++)
        {
            Console.WriteLine(a);
            numbers.Add(buttons[a](0));
            for (var b = 0; b < buttons.Count; b++)
            {
                Console.WriteLine($"{a} {b}");
                numbers.Add(buttons[a](buttons[b](0)));
                for (var c = 0; c < buttons.Count; c++)
                {
                    Console.WriteLine($"{a} {b} {c}");
                    numbers.Add(buttons[a](buttons[b](buttons[c](0))));
                }
            }
        }
        
        return numbers.Sum();
    }

    private static int Append(int numbers, int number)
    {
        if (numbers == 0) return number;

        var result = string.Concat(numbers, number);
        return int.Parse(result);
    }
    
    private static int Multiply(int numbers, int number)
    {
        if (numbers == 0) return 0;

        var result = numbers * number;
        return result;
    }
    
    private static int Divide(int numbers, int number)
    {
        if (numbers == 0) return 0;

        var result = numbers / number;
        return result;
    }
    
    private static int Replace(int numbers, int a, int b)
    {
        var result = numbers.ToString().Replace(a.ToString(), b.ToString());
        return int.Parse(result);
    }

    public static int Octal(int numbers)
    {
        var result = Convert.ToString(numbers, 8);
        return int.Parse(result);
    }
    
    public static int Bksp(int numbers)
    {
        if (numbers < 10) return 0;

        var result = numbers.ToString();
        result= result[..^1];
        return int.Parse(result);
    }
}