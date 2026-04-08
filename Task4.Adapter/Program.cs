using System;

var internalEngine = new AnalyzerEngine(new InternalParser());
var externalEngine = new AnalyzerEngine(new ExternalParserAdapter(new ThirdPartyParser()));

Console.WriteLine("Task4 AFTER (Adapter)");
Console.WriteLine(internalEngine.BuildAstRoot("code"));
Console.WriteLine(externalEngine.BuildAstRoot("code"));

public interface IAstProvider
{
    string Parse(string source);
}

public sealed class InternalParser : IAstProvider
{
    public string Parse(string source) => "InternalMain";
}

public sealed class ThirdPartyParser
{
    public string BuildTree(string text) => "ExternalMain";
}

public sealed class ExternalParserAdapter : IAstProvider
{
    private readonly ThirdPartyParser _adaptee;

    public ExternalParserAdapter(ThirdPartyParser adaptee)
    {
        _adaptee = adaptee;
    }

    public string Parse(string source)
    {
        return _adaptee.BuildTree(source);
    }
}

public sealed class AnalyzerEngine
{
    private readonly IAstProvider _provider;

    public AnalyzerEngine(IAstProvider provider)
    {
        _provider = provider;
    }

    public string BuildAstRoot(string source)
    {
        return _provider.Parse(source);
    }
}