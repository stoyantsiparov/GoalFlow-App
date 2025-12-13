using System.Collections.ObjectModel;
using GoalFlowApp.Helpers;
using GoalFlowApp.Models;
using GoalFlowApp.Services;

namespace GoalFlowApp;

public partial class ToDOGoal : ContentPage
{
    private readonly DataService _dataService;

    public ObservableCollection<Goal> FilteredGoals { get; } = new();

    public ToDOGoal(DataService dataService)
    {
        InitializeComponent();
        _dataService = dataService;
        BindingContext = this;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        // Refresh the list every time the page appears to show the most up-to-date status
        LoadFilteredGoals();
    }

    /// <summary>
    /// Filters the global list of goals to show only those that need action today.
    /// Logic:
    /// - If never completed -> Show.
    /// - Daily -> Show if not done today.
    /// - Weekly -> Show if not done within the current week.
    /// - Monthly -> Show if not done within the current month.
    /// </summary>
    private void LoadFilteredGoals()
    {
        FilteredGoals.Clear();

        var goalsForToday = _dataService.Goals.Where(g =>
        {
            // If it has never been completed, it's always a "To-Do"
            if (!g.Achievements.Any()) return true;

            // Check based on frequency
            return g.Frequency switch
            {
                // Show if NOT achieved today
                GoalFrequency.Daily => !g.Achievements.Any(a => a.Date.Date == DateTime.Today.Date),

                // Show if NOT achieved this week (using Helper)
                GoalFrequency.Weekly => !g.Achievements.Any(a => DateHelper.IsDateInCurrentWeek(a.Date)),

                // Show if NOT achieved this month (using Helper)
                GoalFrequency.Monthly => !g.Achievements.Any(a => DateHelper.IsDateInCurrentMonth(a.Date)),

                // One-time goals (None) that have achievements (checked at the top) should not be shown again
                GoalFrequency.None => false,

                _ => false
            };
        });

        foreach (var goal in goalsForToday)
        {
            FilteredGoals.Add(goal);
        }
    }

    /// <summary>
    /// Called when the checkmark button is clicked to mark a goal as completed.
    /// </summary>
    private async void OnCheckmarkClicked(object sender, EventArgs e)
    {
        if (sender is ImageButton button && button.BindingContext is Goal goal)
        {
            Achievement newAchievement = new Achievement
            {
                GoalId = goal.Id,
                Date = DateTime.Today.Date,
                Points = 10,
                Goal = goal
            };

            // Add achievement to memory
            goal.Achievements.Add(newAchievement);

            // Persist changes to the JSON file
            _dataService.SaveOrUpdateGoal(goal);

            // Remove from the filtered To-Do list
            if (FilteredGoals.Contains(goal))
            {
                FilteredGoals.Remove(goal);
            }

            await DisplayAlert("Good Job! 🎉", $"You earned 10 points for: {goal.Description}", "Super!");
        }
    }

    /// <summary>
    /// Navigates to the details page of the selected goal.
    /// </summary>
    private async void OnItemSelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Goal selected)
        {
            await Navigation.PushAsync(new GoalDetails(_dataService, selected.Id, null));
        }
        // Deselect item to allow clicking it again later
        ((CollectionView)sender).SelectedItem = null;
    }
}