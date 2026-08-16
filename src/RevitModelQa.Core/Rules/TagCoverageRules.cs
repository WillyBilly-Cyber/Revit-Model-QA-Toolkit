using RevitModelQa.Core.Models;

namespace RevitModelQa.Core.Rules;

public sealed class UntaggedElementRule(string category) : IModelRule
{
    public string RuleId => $"TAG-{category.ToUpperInvariant()}-MISSING";

    public IReadOnlyList<QaFinding> Evaluate(ModelSnapshot snapshot)
    {
        var taggedElementIds = (snapshot.Tags ?? [])
            .Where(tag => string.Equals(
                tag.Category,
                category,
                StringComparison.OrdinalIgnoreCase))
            .Select(tag => tag.TaggedElementId)
            .ToHashSet();

        return snapshot.Elements
            .Where(element =>
                string.Equals(element.Category, category, StringComparison.OrdinalIgnoreCase) &&
                !taggedElementIds.Contains(element.ElementId))
            .Select(element => new QaFinding(
                RuleId,
                FindingSeverity.Warning,
                $"{category} element has no matching tag.",
                element.ElementId,
                element.Category,
                element.Location,
                $"Place a {category.ToLowerInvariant()} tag or document why this element is intentionally untagged."))
            .OrderBy(finding => finding.ElementId)
            .ToArray();
    }
}

public sealed class DuplicateTagRule(string category) : IModelRule
{
    public string RuleId => $"TAG-{category.ToUpperInvariant()}-DUPLICATE";

    public IReadOnlyList<QaFinding> Evaluate(ModelSnapshot snapshot)
    {
        return (snapshot.Tags ?? [])
            .Where(tag => string.Equals(
                tag.Category,
                category,
                StringComparison.OrdinalIgnoreCase))
            .GroupBy(tag => tag.TaggedElementId)
            .Where(group => group.Count() > 1)
            .SelectMany(group => group.Select(tag => new QaFinding(
                RuleId,
                FindingSeverity.Warning,
                $"Element {group.Key} has {group.Count()} {category.ToLowerInvariant()} tags.",
                tag.TagId,
                tag.Category,
                tag.Location,
                $"Remove the duplicate {category.ToLowerInvariant()} tag or document the intentional duplication.")))
            .OrderBy(finding => finding.ElementId)
            .ToArray();
    }
}
