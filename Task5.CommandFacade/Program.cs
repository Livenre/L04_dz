using System;
using System.Collections.Generic;

var facade = new AnalyzerFacade();
var result = facade.Run("function Main() { call Print(); }");

Console.WriteLine("Task5 AFTER (Command + Facade)");
Console.WriteLine(result.Report);

Console.WriteLine("\nCommand Log:");
foreach (var entry in result.Log)
{
    Console.WriteLine(" - " + entry);
}

public sealed class AstDocument
{
    public string Source { get; set; } = string.Empty;
}

public sealed class AstParser
{
    public AstDocument Parse(string source) => new() { Source = source };
}

public sealed class ReportService
{
    public string Build(AstDocument ast) => "Report for: " + ast.Source;
}

public interface IAstCommand
{
    string Name { get; }
    void Execute(AstDocument ast);
}

public sealed class NormalizeNamesCommand : IAstCommand
{
    public string Name => "NormalizeNames";

    public void Execute(AstDocument ast)
    {
        ast.Source = ast.Source.Replace("Print", "print");
    }
}

public sealed class SortImportsCommand : IAstCommand
{
    public string Name => "SortImports";

    public void Execute(AstDocument ast)
    {
        ast.Source = ast.Source.Replace("import B; import A;", "import A; import B;");
    }
}

public sealed class CommandBus
{
    private readonly List<string> _log = new();

    public void Execute(AstDocument ast, IEnumerable<IAstCommand> commands)
    {
        foreach (var cmd in commands)
        {
            cmd.Execute(ast);
            _log.Add($"[{DateTime.UtcNow:O}] Executed: {cmd.Name}");
        }
    }

    public IReadOnlyList<string> GetLog() => _log;
}

public sealed record AnalysisResult(string Report, IReadOnlyList<string> Log);

public sealed class AnalyzerFacade
{
    private readonly AstParser _parser = new();
    private readonly ReportService _reporter = new();
    private readonly CommandBus _commandBus = new();

    public AnalysisResult Run(string source)
    {

        var ast = _parser.Parse(source);

        var commands = new List<IAstCommand>
        {
            new NormalizeNamesCommand(),
            new SortImportsCommand()
        };

        _commandBus.Execute(ast, commands);

        var report = _reporter.Build(ast);

        return new AnalysisResult(report, _commandBus.GetLog());
    }
}