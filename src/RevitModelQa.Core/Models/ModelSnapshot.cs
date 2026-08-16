namespace RevitModelQa.Core.Models;

public sealed record ModelSnapshot(
    IReadOnlyList<ModelElement> Elements,
    IReadOnlyList<ModelTag>? Tags = null);

public sealed record ModelElement(
    int ElementId,
    string Category,
    string FamilyName,
    string TypeName,
    IReadOnlyDictionary<string, string?> Parameters,
    ModelLocation? Location = null);

public sealed record ModelLocation(double X, double Y, double Z);

public sealed record ModelTag(
    int TagId,
    string Category,
    int TaggedElementId,
    string? Text,
    ModelLocation? Location = null);
