using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using RevitModelQa.Core.Engine;
using RevitModelQa.Core.Models;
using RevitModelQa.Core.Rules;

namespace RevitModelQa.Review;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private readonly ObservableCollection<FindingRow> _findings = [];
    private readonly ICollectionView _findingsView;

    public MainWindow()
    {
        InitializeComponent();
        _findingsView = CollectionViewSource.GetDefaultView(_findings);
        _findingsView.Filter = FilterFinding;
        FindingsGrid.ItemsSource = _findingsView;
        RunChecks();
    }

    private void RunChecks_Click(object sender, RoutedEventArgs e) => RunChecks();

    private void RunChecks()
    {
        var snapshot = new ModelSnapshot(
            [
                new ModelElement(
                    101,
                    "Rooms",
                    "Room",
                    "Default",
                    new Dictionary<string, string?>
                    {
                        ["Name"] = "Lobby",
                        ["Number"] = "100"
                    }),
                new ModelElement(
                    102,
                    "Rooms",
                    "Room",
                    "Default",
                    new Dictionary<string, string?>
                    {
                        ["Name"] = string.Empty,
                        ["Number"] = "100"
                    }),
                new ModelElement(
                    103,
                    "Rooms",
                    "Room",
                    "Default",
                    new Dictionary<string, string?>
                    {
                        ["Name"] = "Conference",
                        ["Number"] = null
                    })
            ],
            [
                new ModelTag(900, "Rooms", 101, "100"),
                new ModelTag(901, "Rooms", 101, "100")
            ]);

        var rules = new IModelRule[]
        {
            new RequiredParameterRule("Rooms", ["Name", "Number"]),
            new DuplicateParameterValueRule("Rooms", "Number"),
            new UntaggedElementRule("Rooms"),
            new DuplicateTagRule("Rooms")
        };
        var findings = new QaEngine(rules).Run(snapshot);

        _findings.Clear();
        foreach (var finding in findings)
        {
            _findings.Add(new FindingRow(finding));
        }

        ElementsCheckedText.Text = snapshot.Elements.Count.ToString();
        OpenFindingsText.Text = findings.Count.ToString();
        RulesExecutedText.Text = rules.Length.ToString();
        _findingsView.Refresh();
    }

    private void SeverityFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        _findingsView?.Refresh();
    }

    private bool FilterFinding(object item)
    {
        if (SeverityFilter.SelectedIndex <= 0 ||
            item is not FindingRow finding)
        {
            return true;
        }

        FindingSeverity selectedSeverity = SeverityFilter.SelectedIndex switch
        {
            1 => FindingSeverity.Error,
            2 => FindingSeverity.Warning,
            3 => FindingSeverity.Info,
            _ => finding.SeverityValue
        };

        return finding.SeverityValue == selectedSeverity;
    }

    private void FindingsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (FindingsGrid.SelectedItem is FindingRow finding)
        {
            Title = $"Revit Model QA | Element {finding.ElementId}";
        }
    }
}

public sealed class FindingRow(QaFinding finding)
{
    public string Severity => finding.Severity.ToString();
    public FindingSeverity SeverityValue => finding.Severity;
    public string RuleId => finding.RuleId;
    public string ElementId => finding.ElementId?.ToString() ?? "Model";
    public string Message => finding.Message;
    public string Remediation => finding.Remediation;
}