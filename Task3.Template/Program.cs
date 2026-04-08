using System;
using System.Collections.Generic;

var strict = new StrictAnalyzer();
var relaxed = new RelaxedAnalyzer();

Console.WriteLine("Task3 AFTER (Template)");
Console.WriteLine("Strict:  " + string.Join(", ", strict.Analyze("source")));
Console.WriteLine("Relaxed: " + string.Join(", ", relaxed.Analyze("source")));

public abstract class AnalyzerTemplate
{
    public List<string> Analyze(string source)
    {
        var log = new List<string>
        {
            Prepare(source),
            Walk(),
            Validate(),
            Report()
        };

        return log;
    }

    protected abstract string Prepare(string source);
    protected abstract string Walk();
    protected abstract string Validate();

    protected virtual string Report() => "report";
}

public sealed class StrictAnalyzer : AnalyzerTemplate
{
    protected override string Prepare(string source) => "prepare(strict)";

    protected override string Walk() => "walk(strict)";

    protected override string Validate() => "validate(all rules)";
}

public sealed class RelaxedAnalyzer : AnalyzerTemplate
{
    protected override string Prepare(string source) => "prepare(relaxed)";

    protected override string Walk() => "walk(relaxed)";

    protected override string Validate() => "validate(core rules)";
}