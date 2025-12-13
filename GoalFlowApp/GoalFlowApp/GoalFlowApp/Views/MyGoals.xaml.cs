using System.Collections.ObjectModel;
using GoalFlowApp.Models;
using GoalFlowApp.Services;

namespace GoalFlowApp;

public partial class MyGoals : ContentPage
{
    private readonly DataService _dataService;

    public ObservableCollection<Goal> FilteredGoals { get; } = new();

    public MyGoals(DataService dataService)
    {
        InitializeComponent();
        _dataService = dataService;

        // Initial load of all goals
        LoadGoals(null);

        // Subscribe to collection changes to keep the UI in sync with data service
        _dataService.Goals.CollectionChanged += GoalsCollectionChanged;

        BindingContext = this;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        // Refresh the list when returning to the page to ensure updates (edits/deletes) are reflected
        LoadGoals(null);
    }

    /// <summary>
    /// Handles changes in the underlying data service collection (e.g., when a goal is deleted elsewhere).
    /// Ensures the UI collection stays synchronized.
    /// </summary>
    private void GoalsCollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
    {
        // UI updates must happen on the Main Thread
        MainThread.BeginInvokeOnMainThread(() =>
        {
            // Remove deleted items from the local view
            if (e.OldItems is IList<Goal> oldGoals)
            {
                foreach (var goal in oldGoals)
                {
                    FilteredGoals.Remove(goal);
                }
            }

            // Add new items to the local view
            if (e.NewItems is IList<Goal> newGoals)
            {
                foreach (var goal in newGoals)
                {
                    FilteredGoals.Add(goal);
                }
            }
        });
    }

    /// <summary>
    /// Handles navigation when a specific goal is selected from the list.
    /// </summary>
    private async void OnItemSelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Goal selectedGoal)
        {
            // Navigate to details page
            await Navigation.PushAsync(new GoalDetails(_dataService, selectedGoal.Id));
        }
        // Deselect item to allow re-selection
        ((CollectionView)sender).SelectedItem = null;
    }

    /// <summary>
    /// Handles clicks on category filter buttons.
    /// Extracts the category type from the CommandParameter.
    /// </summary>
    private void OnFilterButtonClicked(object sender, EventArgs e)
    {
        string action = null;

        if (sender is BindableObject bindable && bindable.GetValue(Button.CommandParameterProperty) is string parameter)
        {
            action = parameter;
        }

        LoadGoals(action);
    }

    /// <summary>
    /// Filters and populates the FilteredGoals collection based on the selected category.
    /// </summary>
    private void LoadGoals(string filterAction)
    {
        IEnumerable<Goal> result = _dataService.Goals.AsEnumerable();

        if (filterAction != "All" && Enum.TryParse<GoalType>(filterAction, true, out var parsedType))
        {
            result = result.Where(g => g.Type == parsedType);
        }

        FilteredGoals.Clear();
        foreach (var item in result)
        {
            FilteredGoals.Add(item);
        }
    }

    /// <summary>
    /// Navigates to the SelectGoalType page when the Add button is clicked.
    /// </summary>
    private async void OnAddButtonClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new SelectGoalType(_dataService));
    }
}