using RevitModelQa.Core.Models;

namespace RevitModelQa.Core.Rules;

public sealed class DuplicateParameterValueRule : IModelRule
{
    private readonly string _category;
    private readonly string _parameterName;

    public DuplicateParameterValueRule(string category, string parameterName)
    {
        _category = category;
        _parameterName = parameterName;
    }

    public string RuleId =>
        $"DUPLICATE-{_category.ToUpperInvariant()}-{_parameterName.ToUpperInvariant()}";

    public IReadOnlyList<QaFinding> Evaluate(ModelSnapshot snapshot)
    {
        var candidates = snapshot.Elements
            .Where(element => string.Equals(
                element.Category,
                _category,
                StringComparison.OrdinalIgnoreCase))
            .Select(element => new
            {
                Element = element,
                Value = ReadValue(element)
            })
            .Where(candidate => !string.IsNullOrWhiteSpace(candidate.Value))
            .ToArray();

        var duplicateValues = candidates
            .GroupBy(candidate => candidate.Value!, StringComparer.OrdinalIgnoreCase)
            .Where(group => group.Count() > 1)
            .ToDictionary(group => group.Key, StringComparer.OrdinalIgnoreCase);

        return candidates
            .Where(candidate => duplicateValues.ContainsKey(candidate.Value!))
            .Select(candidate => new QaFinding(
                RuleId,
                FindingSeverity.Warning,
                $"Value '{candidate.Value}' is duplicated for parameter '{_parameterName}'.",
                candidate.Element.ElementId,
                candidate.Element.Category,
                candidate.Element.Location,
                $"Assign a unique '{_parameterName}' value to this {_category.ToLowerInvariant()}."))
            .OrderBy(finding => finding.ElementId)
            .ToArray();
    }

    private string? ReadValue(ModelElement element)
    {
        return element.Parameters.TryGetValue(_parameterName, out var value)
            ? value?.Trim()
            : null;
    }
}
