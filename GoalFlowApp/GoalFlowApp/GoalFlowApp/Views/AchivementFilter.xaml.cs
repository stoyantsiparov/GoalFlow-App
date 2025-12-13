using GoalFlowApp.Models;
using GoalFlowApp.Services;

namespace GoalFlowApp;

public partial class AchivementFilter : ContentPage
{
    private readonly DataService _dataService;

    public CategoryStats FinanceStats { get; set; }
    public CategoryStats LearningStats { get; set; }
    public CategoryStats SportStats { get; set; }
    public CategoryStats PersonalStats { get; set; }

    public AchivementFilter(DataService dataService)
    {
        InitializeComponent();
        _dataService = dataService;

        // Initialize category statistics with default values and images
        FinanceStats = new CategoryStats { Type = GoalType.Finance, Title = "Финанси", ImageSource = "fingoal.png" };
        LearningStats = new CategoryStats { Type = GoalType.Learning, Title = "Образование", ImageSource = "edugoal.png" };
        SportStats = new CategoryStats { Type = GoalType.Sport, Title = "Здраве и Спорт", ImageSource = "healthgoal.png" };
        PersonalStats = new CategoryStats { Type = GoalType.Personal, Title = "Лично Развитие", ImageSource = "personalgoal.png" };

        BindingContext = this;

        // Subscribe to collection changes to update stats in real-time
        if (_dataService?.Goals != null)
        {
            _dataService.Goals.CollectionChanged += (s, e) => LoadAchievementStats();
        }
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        LoadAchievementStats();
    }

    /// <summary>
    /// Calculates and updates the achievement statistics for all categories based on the current data.
    /// It aggregates points and counts from the DataService.
    /// </summary>
    private void LoadAchievementStats()
    {
        if (_dataService?.Goals == null) return;

        // Flatten the list of all achievements across all goals
        var allAchievements =
            from goal in _dataService.Goals
            where goal.Achievements != null
            from achievement in goal.Achievements
            select new { goal.Type, achievement.Points };

        // Group achievements by category type and calculate totals
        var achievementsSummary =
            from ach in allAchievements
            group ach by ach.Type into categoryGroup
            select new AchievementSummary
            {
                Type = categoryGroup.Key,
                TotalPoints = categoryGroup.Sum(a => a.Points),
                TotalCount = categoryGroup.Count()
            };

        // Create a dictionary for quick lookup
        var achievementDict = achievementsSummary.ToDictionary(a => a.Type);

        // Update the UI models
        UpdateStats(FinanceStats, achievementDict);
        UpdateStats(LearningStats, achievementDict);
        UpdateStats(SportStats, achievementDict);
        UpdateStats(PersonalStats, achievementDict);
    }

    /// <summary>
    /// Updates a single CategoryStats object with data from the calculated dictionary.
    /// </summary>
    private void UpdateStats(CategoryStats stats, Dictionary<GoalType, AchievementSummary> dict)
    {
        if (dict.TryGetValue(stats.Type, out AchievementSummary data))
        {
            stats.Points = data.TotalPoints;
            stats.Count = data.TotalCount;
        }
        else
        {
            // Reset to zero if no achievements exist for this category
            stats.Points = 0;
            stats.Count = 0;
        }
    }

    /// <summary>
    /// Handles the tap event on a category card.
    /// Navigates to the detailed history page for the selected category.
    /// </summary>
    private async void OnCategoryTapped(object sender, EventArgs e)
    {
        // Check which element was tapped and retrieve its binding context
        if (sender is Element element && element.BindingContext is CategoryStats stats)
        {
            // Navigate to the details page, passing the selected category type and title
            await Navigation.PushAsync(new CategoryAchievementsPage(_dataService, stats.Type, stats.Title));
        }
    }
}