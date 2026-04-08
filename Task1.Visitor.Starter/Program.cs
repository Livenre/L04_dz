using System;
using System.Collections.Generic;

var analyzer = new AnalyzerCore();
var findings = analyzer.Analyze(
    new List<AstNode>
    {
        new AstNode("Function", "Main"),
        new AstNode("Call", "Print"),
        new AstNode("Call", "Log"),
        new AstNode("Literal", "\"ok\"")
    });

Console.WriteLine("Task1 BEFORE");
Console.WriteLine(string.Join(" | ", findings));

public sealed record AstNode(string Type, string Name);

public sealed class AnalyzerCore
{
    public List<string> Analyze(List<AstNode> nodes)
    {
        var findings = new List<string>();
        var functionCount = 0;
        var callCount = 0;
        var literalCount = 0;

        // Погано: логіка обходу AST зашита через умовний зоопарк.
        foreach (var node in nodes)
        {
            if (node.Type == "Function")
            {
                functionCount++;
                findings.Add("Function: " + node.Name);
            }
            else if (node.Type == "Call")
            {
                callCount++;
                findings.Add("Call: " + node.Name);
            }
            else if (node.Type == "Literal")
            {
                literalCount++;
                findings.Add("Literal: " + node.Name);
            }
        }

        findings.Add($"Summary F={functionCount}, C={callCount}, L={literalCount}");
        return findings;
    }
}
