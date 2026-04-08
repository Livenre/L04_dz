using System;
using System.Collections.Generic;
using System.Linq;

var context = new AstContext(FunctionCount: 0, HasForbiddenCall: true, MaxDepth: 9);

var engineAccumulate = new RuleEngine(ValidationPolicy.Accumulate);
var diagnosticsAccumulate = engineAccumulate.Validate(context);

Console.WriteLine("Task2 AFTER (Chain - Accumulate Mode)");
Console.WriteLine(string.Join(" | ", diagnosticsAccumulate));

var engineFailFast = new RuleEngine(ValidationPolicy.FailFast);
var diagnosticsFailFast = engineFailFast.Validate(context);

Console.WriteLine("\nTask2 AFTER (Chain - FailFast Mode)");
Console.WriteLine(string.Join(" | ", diagnosticsFailFast));

public sealed record AstContext(int FunctionCount, bool HasForbiddenCall, int MaxDepth);

public enum ValidationPolicy
{
    FailFast,
    Accumulate
}

public interface IRuleHandler
{
    IRuleHandler SetNext(IRuleHandler next);
    IEnumerable<string> Handle(AstContext context, ValidationPolicy policy);
}

public abstract class BaseRuleHandler : IRuleHandler
{
    private IRuleHandler? _next;

    public IRuleHandler SetNext(IRuleHandler next)
    {
        _next = next;
        return next;
    }

    protected IEnumerable<string> PassToNext(AstContext context, ValidationPolicy policy)
    {
        return _next?.Handle(context, policy) ?? Enumerable.Empty<string>();
    }

    public abstract IEnumerable<string> Handle(AstContext context, ValidationPolicy policy);
}

public sealed class FunctionCountHandler : BaseRuleHandler
{
    public override IEnumerable<string> Handle(AstContext context, ValidationPolicy policy)
    {
        var errors = new List<string>();

        if (context.FunctionCount < 1)
        {
            errors.Add("Too few functions.");
            if (policy == ValidationPolicy.FailFast) return errors;
        }

        return errors.Concat(PassToNext(context, policy));
    }
}

public sealed class ForbiddenCallHandler : BaseRuleHandler
{
    public override IEnumerable<string> Handle(AstContext context, ValidationPolicy policy)
    {
        var errors = new List<string>();

        if (context.HasForbiddenCall)
        {
            errors.Add("Forbidden call detected.");
            if (policy == ValidationPolicy.FailFast) return errors;
        }

        return errors.Concat(PassToNext(context, policy));
    }
}

public sealed class DepthHandler : BaseRuleHandler
{
    public override IEnumerable<string> Handle(AstContext context, ValidationPolicy policy)
    {
        var errors = new List<string>();

        if (context.MaxDepth > 5)
        {
            errors.Add("Depth is too high.");
            if (policy == ValidationPolicy.FailFast) return errors;
        }

        return errors.Concat(PassToNext(context, policy));
    }
}

public sealed class RuleEngine
{
    private readonly IRuleHandler _chainRoot;
    private readonly ValidationPolicy _policy;

    public RuleEngine(ValidationPolicy policy)
    {
        _policy = policy;

        var root = new FunctionCountHandler();
        root.SetNext(new ForbiddenCallHandler())
            .SetNext(new DepthHandler());

        _chainRoot = root;
    }

    public List<string> Validate(AstContext context)
    {
        return _chainRoot.Handle(context, _policy).ToList();
    }
}