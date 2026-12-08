using AOC.Common;

namespace AOC2026._08;

public class Day08A : Day
{
    protected override object Run()
    {
        var input = GetInputAsStringArray();
        var seed = input[0].Split(" ")[1];
        var passwordStart = input[1].Split(" ")[2].ToInt();
        var passwordLength = input[2].Split(" ")[2].ToInt();
        
        var minLength = passwordStart + passwordLength + 1;
        var password = new char[minLength];

        for (var i = 0; i < seed.Length; i++)
        {
            password[i] = seed[i];
        }

        var index = seed.Length;
        for (var i = 0; i < password.Length; i++)
        {
            for (var k = 0; k <= i; k++)
            {
                if (index - k < password.Length)
                {
                    password[index - k] = password[k + i];
                }
            }

            index += i + 2;
        }
        
        var passwordString = new string(password);
        return passwordString.Substring(passwordStart - 1, passwordLength);
    }
}