using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System.Globalization;
using RevitModelQa.Core.Engine;
using RevitModelQa.Core.Models;
using RevitModelQa.Core.Rules;

namespace RevitModelQa.Revit2026.Commands;

[Transaction(TransactionMode.ReadOnly)]
public sealed class RunQaCommand : IExternalCommand
{
    public Result Execute(
        ExternalCommandData commandData,
        ref string message,
        ElementSet elements)
    {
        var document = commandData.Application.ActiveUIDocument?.Document;
        if (document is null)
        {
            message = "Open a Revit document before running model QA.";
            return Result.Failed;
        }

        var snapshot = RevitSnapshotReader.Read(document);
        var rules = new IModelRule[]
        {
            new RequiredParameterRule("Rooms", ["Name", "Number"])
        };
        var findings = new QaEngine(rules).Run(snapshot);

        TaskDialog.Show(
            "Revit Model QA",
            $"Checked {snapshot.Elements.Count} elements and found {findings.Count} issue(s).");

        return Result.Succeeded;
    }
}

internal static class RevitSnapshotReader
{
    public static ModelSnapshot Read(Document document)
    {
        var elements = new FilteredElementCollector(document)
            .WhereElementIsNotElementType()
            .Select(element => new ModelElement(
                element.Id.IntegerValue,
                element.Category?.Name ?? "Uncategorized",
                element.get_Parameter(BuiltInParameter.ELEM_FAMILY_PARAM)?.AsValueString() ?? string.Empty,
                element.Name,
                ReadParameters(element),
                element.Location is LocationPoint point
                    ? new ModelLocation(point.Point.X, point.Point.Y, point.Point.Z)
                    : null))
            .ToArray();

        return new ModelSnapshot(elements, ReadTags(document));
    }

    private static IReadOnlyDictionary<string, string?> ReadParameters(Element element)
    {
        var parameters = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);

        foreach (Parameter parameter in element.Parameters)
        {
            var name = parameter.Definition?.Name;
            if (string.IsNullOrWhiteSpace(name))
            {
                continue;
            }

            // Keep the first definition when a Revit element exposes duplicate
            // display names. Rules should use stable names and categories where
            // possible, but the snapshot remains useful for human review.
            parameters.TryAdd(name, ReadParameterValue(parameter));
        }

        return parameters;
    }

    private static string? ReadParameterValue(Parameter parameter)
    {
        return parameter.StorageType switch
        {
            StorageType.String => parameter.AsString(),
            StorageType.Integer => parameter.AsInteger().ToString(CultureInfo.InvariantCulture),
            StorageType.Double => parameter.AsValueString()
                ?? parameter.AsDouble().ToString(CultureInfo.InvariantCulture),
            StorageType.ElementId => parameter.AsElementId().IntegerValue
                .ToString(CultureInfo.InvariantCulture),
            _ => parameter.AsValueString()
        };
    }

    private static IReadOnlyList<ModelTag> ReadTags(Document document)
    {
        var tags = new List<ModelTag>();

        foreach (var tag in new FilteredElementCollector(document)
                     .OfClass(typeof(IndependentTag))
                     .Cast<IndependentTag>())
        {
            var location = tag.Location is LocationPoint point
                ? new ModelLocation(point.Point.X, point.Point.Y, point.Point.Z)
                : null;

            foreach (var taggedId in tag.GetTaggedLocalElementIds())
            {
                var taggedElement = document.GetElement(taggedId);
                var category = taggedElement?.Category?.Name;
                if (string.IsNullOrWhiteSpace(category))
                {
                    continue;
                }

                tags.Add(new ModelTag(
                    tag.Id.IntegerValue,
                    category,
                    taggedId.IntegerValue,
                    tag.TagText,
                    location));
            }
        }

        return tags;
    }
}
