using RevitModelQa.Core.Engine;
using RevitModelQa.Core.Models;
using RevitModelQa.Core.Rules;

namespace RevitModelQa.Core.Tests;

public sealed class RequiredParameterRuleTests
{
    [Fact]
    public void ReportsMissingRequiredParameter()
    {
        var snapshot = new ModelSnapshot(
        [
            new ModelElement(
                102,
                "Rooms",
                "Room",
                "Default",
                new Dictionary<string, string?>
                {
                    ["Name"] = string.Empty,
                    ["Number"] = "101"
                },
                new ModelLocation(10, 0, 0))
        ]);

        var rule = new RequiredParameterRule("Rooms", ["Name", "Number"]);

        var findings = rule.Evaluate(snapshot);

        var finding = Assert.Single(findings);
        Assert.Equal("PARAM-ROOMS-REQUIRED", finding.RuleId);
        Assert.Equal(FindingSeverity.Error, finding.Severity);
        Assert.Equal(102, finding.ElementId);
        Assert.Contains("Name", finding.Message);
    }

    [Fact]
    public void IgnoresElementsOutsideConfiguredCategory()
    {
        var snapshot = new ModelSnapshot(
        [
            new ModelElement(
                201,
                "Doors",
                "Door",
                "Single",
                new Dictionary<string, string?>())
        ]);

        var findings = new RequiredParameterRule("Rooms", ["Name"]).Evaluate(snapshot);

        Assert.Empty(findings);
    }
}

public sealed class QaEngineTests
{
    [Fact]
    public void ReturnsFindingsInStableSeverityAndElementOrder()
    {
        var snapshot = new ModelSnapshot(
        [
            new ModelElement(
                300,
                "Rooms",
                "Room",
                "Default",
                new Dictionary<string, string?>()),
            new ModelElement(
                100,
                "Rooms",
                "Room",
                "Default",
                new Dictionary<string, string?>())
        ]);

        var findings = new QaEngine(
        [
            new RequiredParameterRule("Rooms", ["Name"])
        ]).Run(snapshot);

        Assert.Equal([100, 300], findings.Select(finding => finding.ElementId));
    }
}

public sealed class DuplicateParameterValueRuleTests
{
    [Fact]
    public void ReportsEveryElementInDuplicateValueGroup()
    {
        var snapshot = new ModelSnapshot(
        [
            Room(101, "100"),
            Room(102, "100"),
            Room(103, "101")
        ]);

        var findings = new DuplicateParameterValueRule("Rooms", "Number")
            .Evaluate(snapshot);

        Assert.Equal([101, 102], findings.Select(finding => finding.ElementId));
        Assert.All(findings, finding =>
            Assert.Equal(FindingSeverity.Warning, finding.Severity));
    }

    [Fact]
    public void IgnoresBlankValues()
    {
        var snapshot = new ModelSnapshot(
        [
            Room(201, string.Empty),
            Room(202, string.Empty)
        ]);

        var findings = new DuplicateParameterValueRule("Rooms", "Number")
            .Evaluate(snapshot);

        Assert.Empty(findings);
    }

    private static ModelElement Room(int elementId, string number) =>
        new(
            elementId,
            "Rooms",
            "Room",
            "Default",
            new Dictionary<string, string?> { ["Number"] = number });
}

public sealed class TagCoverageRuleTests
{
    [Fact]
    public void ReportsRoomsWithoutTags()
    {
        var snapshot = new ModelSnapshot(
            [Room(101), Room(102)],
            [new ModelTag(900, "Rooms", 101, "100")]);

        var findings = new UntaggedElementRule("Rooms").Evaluate(snapshot);

        var finding = Assert.Single(findings);
        Assert.Equal(102, finding.ElementId);
        Assert.Equal("TAG-ROOMS-MISSING", finding.RuleId);
    }

    [Fact]
    public void ReportsEveryDuplicateTagForAnElement()
    {
        var snapshot = new ModelSnapshot(
            [Room(101)],
            [
                new ModelTag(900, "Rooms", 101, "100"),
                new ModelTag(901, "Rooms", 101, "100")
            ]);

        var findings = new DuplicateTagRule("Rooms").Evaluate(snapshot);

        Assert.Equal([900, 901], findings.Select(finding => finding.ElementId));
    }

    private static ModelElement Room(int elementId) =>
        new(
            elementId,
            "Rooms",
            "Room",
            "Default",
            new Dictionary<string, string?> { ["Name"] = "Room" });
}
