using RevitModelQa.Core.Models;

namespace RevitModelQa.Core.Rules;

public sealed class RequiredParameterRule : IModelRule
{
    private readonly string _category;
    private readonly IReadOnlyList<string> _requiredParameters;

    public RequiredParameterRule(string category, IEnumerable<string> requiredParameters)
    {
        _category = category;
        _requiredParameters = requiredParameters
            .Where(parameter => !string.IsNullOrWhiteSpace(parameter))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }

    public string RuleId => $"PARAM-{_category.ToUpperInvariant()}-REQUIRED";

    public IReadOnlyList<QaFinding> Evaluate(ModelSnapshot snapshot)
    {
        var findings = new List<QaFinding>();

        foreach (var element in snapshot.Elements.Where(element =>
                     string.Equals(element.Category, _category, StringComparison.OrdinalIgnoreCase)))
        {
            foreach (var parameter in _requiredParameters)
            {
                if (element.Parameters.TryGetValue(parameter, out var value) &&
                    !string.IsNullOrWhiteSpace(value))
                {
                    continue;
                }

                findings.Add(new QaFinding(
                    RuleId,
                    FindingSeverity.Error,
                    $"Required parameter '{parameter}' is empty or missing.",
                    element.ElementId,
                    element.Category,
                    element.Location,
                    $"Populate '{parameter}' for this {_category.ToLowerInvariant()} before issue."));
            }
        }

        return findings;
    }
}
