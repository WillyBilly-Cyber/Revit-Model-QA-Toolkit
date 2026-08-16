using RevitModelQa.Core.Models;

namespace RevitModelQa.Core.Rules;

public interface IModelRule
{
    string RuleId { get; }

    IReadOnlyList<QaFinding> Evaluate(ModelSnapshot snapshot);
}

public enum FindingSeverity
{
    Info,
    Warning,
    Error
}

public sealed record QaFinding(
    string RuleId,
    FindingSeverity Severity,
    string Message,
    int? ElementId,
    string? Category,
    ModelLocation? Location,
    string Remediation);
