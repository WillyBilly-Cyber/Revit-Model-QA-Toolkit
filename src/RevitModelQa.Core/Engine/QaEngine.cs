using RevitModelQa.Core.Models;
using RevitModelQa.Core.Rules;

namespace RevitModelQa.Core.Engine;

public sealed class QaEngine(IEnumerable<IModelRule> rules)
{
    private readonly IReadOnlyList<IModelRule> _rules = rules.ToArray();

    public IReadOnlyList<QaFinding> Run(ModelSnapshot snapshot)
    {
        return _rules
            .SelectMany(rule => rule.Evaluate(snapshot))
            .OrderByDescending(finding => finding.Severity)
            .ThenBy(finding => finding.ElementId)
            .ThenBy(finding => finding.RuleId)
            .ToArray();
    }
}
