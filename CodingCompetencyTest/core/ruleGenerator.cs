using System.Collections.Generic;
using System.Text;
using System.Linq;

public class RuleGenerator
{
    private readonly Dictionary<int, string> rules = new();

    public void AddRule(int input, string output)
    {
        rules[input] = output;
    }

    public string Generate(int number)
    {
        var result = new StringBuilder();

        foreach (var rule in rules.OrderBy(r => r.Key))
        {
            if (number % rule.Key == 0)
                result.Append(rule.Value);
        }

        if (result.Length == 0)
            return number.ToString();

        return result.ToString();
    }
}
