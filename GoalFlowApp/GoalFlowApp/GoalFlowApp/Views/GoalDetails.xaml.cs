using GoalFlowApp.Models;
using GoalFlowApp.Services;

namespace GoalFlowApp;

public partial class GoalDetails : ContentPage
{
    public Goal CurrentGoal { get; private set; }
    private readonly DataService _dataService;

    /// <summary>
    /// If a goalId is provided, it loads the existing goal for editing.
    /// If not, it creates a new goal instance, optionally setting the type based on the selected image.
    /// </summary>
    public GoalDetails(DataService dataService, Guid? goalId, string? initialGoalTypeImage = null)
    {
        InitializeComponent();
        _dataService = dataService;
        CurrentGoal = LoadOrCreateGoal(goalId, initialGoalTypeImage);
        BindingContext = CurrentGoal;
    }

    /// <summary>
    /// Helper method to load an existing goal or instantiate a new one.
    /// </summary>
    private Goal LoadOrCreateGoal(Guid? goalId, string? initialGoalTypeImage)
    {
        if (goalId.HasValue)
        {
            var existingGoal = _dataService.Goals.FirstOrDefault(g => g.Id == goalId.Value);
            if (existingGoal != null) return existingGoal;
        }

        GoalType initialType = DetermineGoalType(initialGoalTypeImage);
        return new Goal { Type = initialType };
    }

    /// <summary>
    /// Determines the GoalType enum based on the filename of the selected image.
    /// </summary>
    private GoalType DetermineGoalType(string? imageFileName)
    {
        if (string.IsNullOrEmpty(imageFileName)) return GoalType.Personal;
        if (imageFileName.Contains("fin")) return GoalType.Finance;
        if (imageFileName.Contains("edu")) return GoalType.Learning;
        if (imageFileName.Contains("health")) return GoalType.Sport;
        if (imageFileName.Contains("personal")) return GoalType.Personal;
        return GoalType.Personal;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        // Setup UI elements based on current goal state
        TypeImage.Source = CurrentGoal.CurrentImage;
        SetFrequencyPickerSelection();
        OnPropertyChanged(nameof(CurrentGoal.Achievements));
    }

    /// <summary>
    /// Synchronizes the Picker control with the goal's actual frequency value.
    /// </summary>
    private void SetFrequencyPickerSelection()
    {
        string selectedText = FrequencyToText(CurrentGoal.Frequency, CurrentGoal.DueDate.HasValue);
        if (TypePicker.ItemsSource is Array items)
        {
            int index = Array.IndexOf(items.Cast<string>().ToArray(), selectedText);
            if (index >= 0 && TypePicker.SelectedIndex != index)
            {
                TypePicker.SelectedIndex = index;
            }
        }
    }

    /// <summary>
    /// Converts the Frequency enum to a user-friendly string for display in the Picker.
    /// </summary>
    private string FrequencyToText(GoalFrequency frequency, bool hasDueDate)
    {
        return frequency switch
        {
            GoalFrequency.Daily => "Ежедневно",
            GoalFrequency.Weekly => "Седмично",
            GoalFrequency.Monthly => "Месечно",
            _ when frequency == GoalFrequency.None && hasDueDate => "Дата",
            _ => "Дата"
        };
    }

    /// <summary>
    /// Converts the selected string from the Picker back to a Frequency enum.
    /// </summary>
    private GoalFrequency TextToFrequency(string selectedText)
    {
        return selectedText switch
        {
            "Ежедневно" => GoalFrequency.Daily,
            "Седмично" => GoalFrequency.Weekly,
            "Месечно" => GoalFrequency.Monthly,
            "Дата" => GoalFrequency.None,
            _ => GoalFrequency.None,
        };
    }

    /// <summary>
    /// Event handler for when the frequency Picker selection changes.
    /// </summary>
    public void OnPickerSelectedIndexChanged(object sender, EventArgs e)
    {
        if (TypePicker.SelectedItem is string selected)
        {
            CurrentGoal.Frequency = TextToFrequency(selected);
            bool isDateSelected = CurrentGoal.Frequency == GoalFrequency.None;

            // Show date picker only if specific date is selected
            DateLabel.IsVisible = isDateSelected;
            DatePicker.IsVisible = isDateSelected;

            // --- AUTOMATIC DUE DATE CALCULATION ---
            DateTime today = DateTime.Today;

            switch (CurrentGoal.Frequency)
            {
                case GoalFrequency.Weekly:
                    // Find next Sunday
                    int daysUntilSunday = ((int)DayOfWeek.Sunday - (int)today.DayOfWeek + 7) % 7;
                    CurrentGoal.DueDate = today.AddDays(daysUntilSunday);
                    break;

                case GoalFrequency.Monthly:
                    // Set to the last day of the current month
                    CurrentGoal.DueDate = new DateTime(today.Year, today.Month, DateTime.DaysInMonth(today.Year, today.Month));
                    break;

                case GoalFrequency.Daily:
                    CurrentGoal.DueDate = today;
                    break;

                case GoalFrequency.None:
                    if (CurrentGoal.DueDate == null) CurrentGoal.DueDate = today;
                    break;
            }
        }
    }

    /// <summary>
    /// Validates and saves the goal, then navigates back to the root page.
    /// </summary>
    public async void OnSaveClicked(object sender, EventArgs e)
    {
        if (!ValidateGoal()) return;

        _dataService.SaveOrUpdateGoal(CurrentGoal);

        if (sender is Button button && button.Text == "Запази")
        {
            await Navigation.PopToRootAsync();
        }
    }

    /// <summary>
    /// Marks the goal as achieved for today, adds points, saves data, and notifies the user.
    /// </summary>
    public async void OnCheckClicked(object sender, EventArgs e)
    {
        if (CurrentGoal == null) return;
        if (!ValidateGoal()) return;

        CurrentGoal.Achievements.Add(new Achievement
        {
            GoalId = CurrentGoal.Id,
            Date = DateTime.Today,
            Points = 10,
            Goal = CurrentGoal
        });

        OnPropertyChanged(nameof(CurrentGoal.Achievements));
        _dataService.SaveOrUpdateGoal(CurrentGoal);

        await DisplayAlert("Поздравления", "Спечелихте 10 точки!", "OK");
        await Navigation.PopToRootAsync();
    }

    /// <summary>
    /// Validates user input fields (Description, Measure, Quantity).
    /// </summary>
    private bool ValidateGoal()
    {
        if (string.IsNullOrWhiteSpace(CurrentGoal.Description))
        {
            DisplayAlert("Грешка", "Моля, въведете описание на целта!", "ОК");
            return false;
        }

        if (string.IsNullOrWhiteSpace(CurrentGoal.Measure))
        {
            DisplayAlert("Грешка", "Моля, въведете мярка!", "ОК");
            return false;
        }

        if (CurrentGoal.Quantity <= 0)
        {
            DisplayAlert("Грешка", "Моля, въведете количество по-голямо от 0!", "ОК");
            return false;
        }

        if (CurrentGoal.Frequency == GoalFrequency.None && CurrentGoal.DueDate == null)
        {
            DisplayAlert("Грешка", "Моля, изберете крайна дата!", "ОК");
            return false;
        }

        return true;
    }

    /// <summary>
    /// Deletes the current goal after user confirmation.
    /// </summary>
    public async void OnDeleteClicked(object sender, EventArgs e)
    {
        if (CurrentGoal == null) return;
        bool answer = await DisplayAlert("Потвърди изтриване", $"Искате ли да изтриете: {CurrentGoal.Description}?", "Да", "Не");
        if (answer)
        {
            _dataService.Remove(CurrentGoal);
            await Navigation.PopAsync();
        }
    }

    /// <summary>
    /// Displays a simple alert containing the history of achievements for this goal.
    /// </summary>
    public async void OnViewAchievementsClicked(object sender, EventArgs e)
    {
        if (CurrentGoal == null || !CurrentGoal.Achievements.Any())
        {
            await DisplayAlert("История", "Няма постижения.", "OK");
            return;
        }
        string achievementList = string.Join("\n", CurrentGoal.Achievements.OrderByDescending(a => a.Date).Select(a => $"• {a.Date:dd.MM.yyyy} - {a.Points} т."));
        await DisplayAlert($"История ({CurrentGoal.Achievements.Count})", achievementList, "OK");
    }
}