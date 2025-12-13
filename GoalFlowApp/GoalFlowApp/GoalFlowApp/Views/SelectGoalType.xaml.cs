using GoalFlowApp.Services;

namespace GoalFlowApp;

public partial class SelectGoalType : ContentPage
{
    private readonly DataService _dataService;

    public SelectGoalType(DataService dataService)
    {
        InitializeComponent();
        _dataService = dataService;
    }

    /// <summary>
    /// Navigates to the GoalDetails page with the selected goal type when a category is tapped.
    /// </summary>
    private async void OnSelectGoalTypeTapped(object sender, EventArgs e)
    {
        if (sender is View view)
        {
            // Retrieve the TapGestureRecognizer from the tapped view
            var tapGesture = view.GestureRecognizers.OfType<TapGestureRecognizer>().FirstOrDefault();

            // Get the command parameter which indicates the goal type
            if (tapGesture?.CommandParameter is string goalType)
            {
                // Navigate to the GoalDetails page, passing null for the goal to indicate a new goal
                await Navigation.PushAsync(new GoalDetails(_dataService, null, goalType));
            }
        }
    }

    /// <summary>
    /// Cancels the operation and navigates back to the previous page.
    /// </summary>
    private async void OnCancelClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}