using System;
using System.Collections.Generic;

public class Question4
{
    public void Run()
    {
        int n = 50;

        var generator = new RuleGenerator();

        generator.AddRule(3, "foo");
        generator.AddRule(4, "baz");
        generator.AddRule(5, "ban");
        generator.AddRule(7, "jazz");
        generator.AddRule(9, "huzz");

        var result = new List<string>();

        for (int i = 1; i <= n; i++)
        {
            result.Add(generator.Generate(i));
        }

        Console.WriteLine(string.Join(", ", result));
    }
}
