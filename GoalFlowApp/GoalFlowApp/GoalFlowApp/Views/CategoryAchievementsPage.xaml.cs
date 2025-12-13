using GoalFlowApp.Models;
using GoalFlowApp.Services;

namespace GoalFlowApp;

public partial class CategoryAchievementsPage : ContentPage
{
    public CategoryAchievementsPage(DataService dataService, GoalType categoryType, string categoryName)
    {
        InitializeComponent();

        // Sets the page title based on the selected category
        LblCategoryTitle.Text = categoryName;

        // Loads data upon initialization
        LoadData(dataService, categoryType);
    }

    /// <summary>
    /// Loads all goals of the specified category, retrieves their achievements,and prepares them for display in the list.
    /// </summary>
    private void LoadData(DataService dataService, GoalType type)
    {
        var list = dataService.Goals
            .Where(g => g.Type == type && g.Achievements != null)
            .SelectMany(g => g.Achievements.Select(a => new AchievementDisplayItem
            {
                GoalTitle = g.Description,
                DateDisplay = a.Date.ToString("dd.MM.yyyy HH:mm"),
                PointsDisplay = $"+{a.Points} pts"
            }))
            .OrderByDescending(x => x.DateDisplay)
            .ToList();

        AchievementsList.ItemsSource = list;
    }

    /// <summary>
    /// Navigates the user back to the previous page.
    /// </summary>
    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}