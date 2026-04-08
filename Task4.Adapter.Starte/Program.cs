using System;

var engine = new AnalyzerEngine();
Console.WriteLine("Task4 BEFORE");
Console.WriteLine(engine.BuildAstRoot("code", useExternal: false));
Console.WriteLine(engine.BuildAstRoot("code", useExternal: true));

public sealed class AnalyzerEngine
{
    public string BuildAstRoot(string source, bool useExternal)
    {
        // Погано: ядро напряму знає обидва API, немає уніфікуючого контракту.
        if (useExternal)
        {
            var external = new ThirdPartyParser();
            return external.BuildTree(source);
        }
        else
        {
            var internalParser = new InternalParser();
            return internalParser.Parse(source);
        }
    }
}

public sealed class InternalParser
{
    public string Parse(string source) => "InternalMain";
}

public sealed class ThirdPartyParser
{
    public string BuildTree(string text) => "ExternalMain";
}
