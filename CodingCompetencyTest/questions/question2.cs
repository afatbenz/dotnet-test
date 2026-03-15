using System;
using System.Text;

public class Question2
{
    public void Run()
    {
        int n = 35;

        for (int i = 1; i <= n; i++)
        {
            var output = new StringBuilder();

            if (i % 3 == 0)
                output.Append("foo");

            if (i % 5 == 0)
                output.Append("bar");

            if (i % 7 == 0)
                output.Append("jazz");

            if (output.Length == 0)
                output.Append(i);

            Console.Write(output.ToString());

            if (i < n)
                Console.Write(", ");
        }

        Console.WriteLine();
    }
}
