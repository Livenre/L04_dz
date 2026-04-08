using System;

var client = new ClientWorkflow();
client.Run();

public sealed class ClientWorkflow
{
    public void Run()
    {
        Console.WriteLine("Task5 BEFORE");

        // Погано: клієнт вручну оркеструє етапи й викликає внутрішні сервіси напряму.
        var parser = new AstParser();
        var ast = parser.Parse("function Main() { call Print(); }");

        var normalizer = new AstTransformer();
        normalizer.NormalizeNames(ast);
        normalizer.SortImports(ast);

        var reporter = new ReportService();
        Console.WriteLine(reporter.Build(ast));
    }
}

public sealed class AstDocument
{
    public string Source { get; set; } = string.Empty;
}

public sealed class AstParser
{
    public AstDocument Parse(string source) => new() { Source = source };
}

public sealed class AstTransformer
{
    public void NormalizeNames(AstDocument ast) => ast.Source = ast.Source.Replace("Print", "print");
    public void SortImports(AstDocument ast) { }
}

public sealed class ReportService
{
    public string Build(AstDocument ast) => "Report for: " + ast.Source;
}
