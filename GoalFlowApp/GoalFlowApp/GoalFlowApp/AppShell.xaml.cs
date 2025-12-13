namespace GoalFlowApp;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // Register all navigation routes for the application
        Routing.RegisterRoute(nameof(AchivementFilter), typeof(AchivementFilter));
        Routing.RegisterRoute(nameof(CategoryAchievementsPage), typeof(CategoryAchievementsPage));
        Routing.RegisterRoute(nameof(MyGoals), typeof(MyGoals));
        Routing.RegisterRoute(nameof(ToDOGoal), typeof(ToDOGoal));
        Routing.RegisterRoute(nameof(GoalDetails), typeof(GoalDetails));
        Routing.RegisterRoute(nameof(SelectGoalType), typeof(SelectGoalType));
    }
}