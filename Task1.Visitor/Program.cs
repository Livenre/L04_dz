using System;
using System.Collections.Generic;

var nodes = new List<IAstNode>
{
    new FunctionNode("Main"),
    new CallNode("Print"),
    new CallNode("Log"),
    new LiteralNode("\"ok\"")
};

var metricsVisitor = new MetricsVisitor();

foreach (var node in nodes)
{
    node.Accept(metricsVisitor);
}

var findings = new List<string>(metricsVisitor.Findings);
findings.Add(metricsVisitor.GetSummary());

Console.WriteLine("Task1 AFTER (Visitor)");
Console.WriteLine(string.Join(" | ", findings));

public interface IAstVisitor
{
    void Visit(FunctionNode node);
    void Visit(CallNode node);
    void Visit(LiteralNode node);
}

public interface IAstNode
{
    void Accept(IAstVisitor visitor);
}

public sealed record FunctionNode(string Name) : IAstNode
{
    public void Accept(IAstVisitor visitor) => visitor.Visit(this);
}

public sealed record CallNode(string Name) : IAstNode
{
    public void Accept(IAstVisitor visitor) => visitor.Visit(this);
}

public sealed record LiteralNode(string Value) : IAstNode
{
    public void Accept(IAstVisitor visitor) => visitor.Visit(this);
}

public sealed class MetricsVisitor : IAstVisitor
{
    private int _functionCount;
    private int _callCount;
    private int _literalCount;

    public List<string> Findings { get; } = new();

    public void Visit(FunctionNode node)
    {
        _functionCount++;
        Findings.Add("Function: " + node.Name);
    }

    public void Visit(CallNode node)
    {
        _callCount++;
        Findings.Add("Call: " + node.Name);
    }

    public void Visit(LiteralNode node)
    {
        _literalCount++;
        Findings.Add("Literal: " + node.Value);
    }

    public string GetSummary() => $"Summary F={_functionCount}, C={_callCount}, L={_literalCount}";
}