using System.Collections.ObjectModel;
using Microsoft.Maui.Storage;
using EmployeeProjectAnalyzer.Models;
using EmployeeProjectAnalyzer.Services;
using System.ComponentModel;

namespace EmployeeProjectAnalyzer;

public partial class MainPage : ContentPage, INotifyPropertyChanged
{
    private string _selectedFilePath;
    private ObservableCollection<CollaborationResult> _collaborationResults;

    public ObservableCollection<CollaborationResult> CollaborationResults
    {
        get => _collaborationResults;
        set
        {
            _collaborationResults = value;
            OnPropertyChanged();
        }
    }

    public new event PropertyChangedEventHandler PropertyChanged;

    protected virtual void OnPropertyChanged([System.Runtime.CompilerServices.CallerMemberName] string propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    public MainPage()
    {
        InitializeComponent();
        CollaborationResults = new ObservableCollection<CollaborationResult>();
        BindingContext = this;
    }

    private async void OnSelectFileClicked(object sender, EventArgs e)
    {
        try
        {
            var fileTypes = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
            {
                { DevicePlatform.iOS, new[] { "public.comma-separated-values-text" } },
                { DevicePlatform.Android, new[] { "text/csv", "text/comma-separated-values" } },
                { DevicePlatform.WinUI, new[] { ".csv" } },
                { DevicePlatform.macOS, new[] { "csv" } },
            });

            var pickOptions = new PickOptions
            {
                PickerTitle = "Select CSV file",
                FileTypes = fileTypes
            };

            var result = await FilePicker.Default.PickAsync(pickOptions);

            if (result != null)
            {
                _selectedFilePath = result.FullPath;
                StatusLabel.Text = $"Selected: {result.FileName}. Analyzing...";
                StatusLabel.TextColor = Colors.Blue;

                // Immediately analyze the selected file
                await AnalyzeData();
            }
        }
        catch (Exception ex)
        {
            StatusLabel.Text = $"Error selecting file: {ex.Message}";
            StatusLabel.TextColor = Colors.Red;
        }
    }

    private async Task AnalyzeData()
    {
        if (string.IsNullOrEmpty(_selectedFilePath))
        {
            StatusLabel.Text = "No file selected.";
            StatusLabel.TextColor = Colors.Red;
            return;
        }

        try
        {
            await Task.Run(() =>
            {
                // Parse CSV file
                var projects = CsvParsingService.ParseCsvFile(_selectedFilePath);

                if (projects.Count == 0)
                {
                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        StatusLabel.Text = "No valid data found in the CSV file.";
                        StatusLabel.TextColor = Colors.Red;
                    });
                    return;
                }

                // Analyze collaborations
                var collaborations = CollaborationAnalysisService.AnalyzeCollaborations(projects);

                if (collaborations.Count == 0)
                {
                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        // Hide results when no collaborations found
                        ResultFrame.IsVisible = false;
                        ResultsGrid.IsVisible = false;
                        CollaborationResults.Clear();

                        StatusLabel.Text = "No collaborations found between employees.";
                        StatusLabel.TextColor = Colors.Orange;
                    });
                    return;
                }

                // Find longest collaboration
                var longestCollaboration = CollaborationAnalysisService.GetLongestCollaboration(collaborations);

                MainThread.BeginInvokeOnMainThread(() =>
                {
                    // Update UI - Show only the projects of the longest collaborating pair
                    CollaborationResults.Clear();

                    // Filter to show only the collaborations of the longest pair
                    var longestPairCollaborations = collaborations
                        .Where(c => c.EmployeeID1 == longestCollaboration.EmployeeID1 &&
                                   c.EmployeeID2 == longestCollaboration.EmployeeID2)
                        .OrderByDescending(c => c.DaysWorkedTogether)
                        .ToList();

                    foreach (var result in longestPairCollaborations)
                    {
                        CollaborationResults.Add(result);
                    }

                    ResultLabel.Text = $"{longestCollaboration.EmployeeID1}, {longestCollaboration.EmployeeID2}, {longestCollaboration.DaysWorkedTogether}";

                    ResultFrame.IsVisible = true;
                    ResultsGrid.IsVisible = true;
                    StatusLabel.Text = $"Analysis complete! Showing {longestPairCollaborations.Count} common projects for the longest collaborating pair.";
                    StatusLabel.TextColor = Colors.Green;
                });
            });
        }
        catch (Exception ex)
        {
            StatusLabel.Text = $"Error analyzing data: {ex.Message}";
            StatusLabel.TextColor = Colors.Red;
        }
    }
}