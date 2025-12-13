using System.Globalization;
using GoalFlowApp.Services;

namespace GoalFlowApp;

public partial class MainPage : ContentPage
{
    private readonly ApiService _apiService;
    private readonly DataService _dataService;

    // Flag to track conversion direction: true = BGN to Foreign, false = Foreign to BGN
    private bool _isBgnToForeign = true;

    public MainPage(DataService dataService, ApiService apiService)
    {
        InitializeComponent();
        _dataService = dataService;
        _apiService = apiService;
        BindingContext = this;
    }

    /// <summary>
    /// Gets total achieved points from all goals.
    /// </summary>
    public string AchievedPoints => _dataService.Goals
        .SelectMany(g => g.Achievements)
        .Sum(a => a.Points)
        .ToString();

    /// <summary>
    /// Gets the ratio of goals with at least one achievement vs total goals.
    /// </summary>
    public string GoalsRatio => $"{_dataService.Goals.Count(g => g.Achievements.Any())}/{_dataService.Goals.Count}";

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        // Refresh statistics on the UI
        OnPropertyChanged(nameof(AchievedPoints));
        OnPropertyChanged(nameof(GoalsRatio));

        // Load Weather Data
        await LoadWeather("София");

        // Load Inspirational Quote
        LblQuote.Text = await _apiService.GetQuoteAsync();

        // Display current USD rate for information purposes only
        var rateString = await _apiService.GetCurrencyAsync("USD");
        LblCurrencyResult.Text = rateString;
    }

    /// <summary>
    /// Fetches weather data for a specific city.
    /// </summary>
    private async Task LoadWeather(string city)
    {
        LblWeather.Text = await _apiService.GetWeatherAsync(city);
    }

    // NAVIGATION HANDLERS

    private async void OnClickAchievements(object sender, EventArgs e) => await Navigation.PushAsync(new AchivementFilter(_dataService));

    private async void OnClickTodo(object sender, EventArgs e) => await Navigation.PushAsync(new ToDOGoal(_dataService));

    private async void OnClickMyGoals(object sender, EventArgs e) => await Navigation.PushAsync(new MyGoals(_dataService));

    // WEATHER & QUOTE LOGIC

    /// <summary>
    /// Prompts the user to enter a city name and updates the weather info.
    /// </summary>
    private async void OnChangeCityClicked(object sender, TappedEventArgs e)
    {
        string city = await DisplayPromptAsync("Град", "Въведете град (напр. София, Варна):");
        if (!string.IsNullOrWhiteSpace(city)) await LoadWeather(city);
    }

    private async void OnRefreshQuoteClicked(object sender, EventArgs e)
    {
        LblQuote.Text = "Зареждане...";
        LblQuote.Text = await _apiService.GetQuoteAsync();
    }

    // CALCULATOR LOGIC

    /// <summary>
    /// Toggles the conversion direction between (BGN->Foreign) and (Foreign->BGN).
    /// </summary>
    private void OnSwapCurrencyClicked(object sender, EventArgs e)
    {
        _isBgnToForeign = !_isBgnToForeign;

        if (_isBgnToForeign)
            LblConversionDirection.Text = "BGN ➡ Чужда";
        else
            LblConversionDirection.Text = "Чужда ➡ BGN";

        // Reset result label
        LblCurrencyResult.Text = "---";
    }

    /// <summary>
    /// Calculates the currency exchange based on the entered amount and selected currency.
    /// Fetches the real-time rate from the API.
    /// </summary>
    private async void OnCalculateCurrencyClicked(object sender, EventArgs e)
    {
        // Hide the keyboard
        EntAmount.IsEnabled = false;
        EntAmount.IsEnabled = true;

        if (double.TryParse(EntAmount.Text, out double amount))
        {
            string selectedCurrency = PckCurrency.SelectedItem?.ToString() ?? "USD";
            LblCurrencyResult.Text = "⏳...";

            // Get the rate string from the API (or fallback)
            string rateString = await _apiService.GetCurrencyAsync(selectedCurrency);

            // Parse the string from the API (or fallback)
            var parts = rateString.Split(' ');

            if (parts.Length >= 4 && double.TryParse(parts[3], NumberStyles.Any, CultureInfo.InvariantCulture, out double currentRate))
            {
                double result = 0;

                if (_isBgnToForeign)
                {
                    result = amount / currentRate;
                    LblCurrencyResult.Text = $"{result:F2} {selectedCurrency}";
                }
                else
                {
                    result = amount * currentRate;
                    LblCurrencyResult.Text = $"{result:F2} BGN";
                }
            }
            else
            {
                LblCurrencyResult.Text = "Грешка данни";
            }
        }
        else
        {
            await DisplayAlert("Грешка", "Моля въведете валидна сума", "OK");
        }
    }
}