using System;
using System.Collections.Generic;

var strict = new StrictAnalyzer();
var relaxed = new RelaxedAnalyzer();

Console.WriteLine("Task3 BEFORE");
Console.WriteLine("Strict:  " + string.Join(", ", strict.Run("source")));
Console.WriteLine("Relaxed: " + string.Join(", ", relaxed.Run("source")));

public sealed class StrictAnalyzer
{
    public List<string> Run(string source)
    {
        // Погано: дублювання каркасу алгоритму.
        var log = new List<string>();
        log.Add("prepare(strict)");
        log.Add("walk(strict)");
        log.Add("validate(all rules)");
        log.Add("report");
        return log;
    }
}

public sealed class RelaxedAnalyzer
{
    public List<string> Run(string source)
    {
        // Погано: майже той самий алгоритм скопійовано.
        var log = new List<string>();
        log.Add("prepare(relaxed)");
        log.Add("walk(relaxed)");
        log.Add("validate(core rules)");
        log.Add("report");
        return log;
    }
}
