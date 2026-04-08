using System;
using System.Collections.Generic;

var diagnostics = new RuleEngine().Validate(new AstContext(
    FunctionCount: 0,
    HasForbiddenCall: true,
    MaxDepth: 9));

Console.WriteLine("Task2 BEFORE");
Console.WriteLine(string.Join(" | ", diagnostics));

public sealed record AstContext(int FunctionCount, bool HasForbiddenCall, int MaxDepth);

public sealed class RuleEngine
{
    public List<string> Validate(AstContext context)
    {
        var diagnostics = new List<string>();

        // Погано: усі правила в одному методі, немає гнучкої послідовності.
        if (context.FunctionCount < 1)
        {
            diagnostics.Add("Too few functions.");
        }

        if (context.HasForbiddenCall)
        {
            diagnostics.Add("Forbidden call detected.");
        }

        if (context.MaxDepth > 5)
        {
            diagnostics.Add("Depth is too high.");
        }

        return diagnostics;
    }
}
