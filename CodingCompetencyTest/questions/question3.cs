using System;
using System.Collections.Generic;

public class Question3
{
    public void Run()
    {
        int n = 30;

        var rules = new Dictionary<int, string>()
        {
            {3, "foo"},
            {4, "baz"},
            {5, "ban"},
            {7, "jazz"},
            {9, "huzz"}
        };

        for (int i = 1; i <= n; i++)
        {
            string output = "";

            foreach (var rule in rules)
            {
                if (i % rule.Key == 0)
                {
                    output += rule.Value;
                }
            }

            if (output == "")
                output = i.ToString();

            Console.Write(output);

            if (i < n)
                Console.Write(", ");
        }

        Console.WriteLine();
    }
}
