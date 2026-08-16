# Revit Model QA Toolkit

A sanitized C#/.NET toolkit for running repeatable quality checks against Revit model data.

This project is intentionally written from generalized BIM-quality concepts rather than copied employer code. It is designed to show how model standards can become explicit, testable rules with structured findings and clickable element references.

## Portfolio goals

- Detect untagged or incompletely documented elements
- Validate required parameters and parameter values
- Identify duplicate parameter values and naming inconsistencies
- Detect untagged elements and duplicate tag references
- Audit views and sheets against project standards
- Produce structured findings that can be reviewed in a WPF interface
- Keep rule logic testable outside the Revit process

## Architecture

```text
Revit document
      ↓
Revit 2026 adapter
      ↓
Portable model snapshot
      ↓
Rule engine
      ↓
QA findings → report / WPF review UI
```

The `RevitModelQa.Core` project contains the portable snapshot, rules, and engine. The Revit adapter is kept separate so the rule logic can be unit-tested without launching Revit.

## Current scope

The first slice establishes:

- A portable model snapshot contract
- Required-parameter validation
- Duplicate-value validation for category-specific parameters
- Tag coverage and duplicate-tag validation
- A deterministic rule execution engine
- Machine-readable findings with element IDs and locations
- Revit instance-parameter extraction with display-safe value conversion
- A small sample snapshot for repeatable development

Planned slices add tag audits, duplicate detection, view/sheet checks, and richer Revit element navigation.

## Technology

- C#
- .NET 8
- Revit API 2026 adapter
- WPF review interface (planned)
- xUnit tests for portable rule behavior

Revit 2026's baseline runtime is .NET 8. The project will document and test the later .NET 10 migration separately rather than claiming compatibility with every Revit 2026 update.

## Build

The portable core can be built without a Revit installation:

```powershell
dotnet build src/RevitModelQa.Core/RevitModelQa.Core.csproj
```

Run the portable test suite with:

```powershell
dotnet test tests/RevitModelQa.Core.Tests/RevitModelQa.Core.Tests.csproj
```

The Revit adapter requires the Revit 2026 SDK. Set `RevitApiPath` to the directory containing `RevitAPI.dll` and `RevitAPIUI.dll` before building that project:

```powershell
dotnet build src/RevitModelQa.Revit2026/RevitModelQa.Revit2026.csproj `
  -p:RevitApiPath="C:\Program Files\Autodesk\Revit 2026"
```

No Autodesk SDK binaries, client secrets, project files, or employer data belong in this repository.

## Sample finding

Each rule returns a stable finding with:

- rule identifier
- severity
- human-readable message
- element ID
- optional category and location
- remediation guidance

That shape is suitable for a WPF data grid, JSON export, or future BIM issue integration.

## License

MIT. See [LICENSE](LICENSE).
