using System.Globalization;
using System.Net.Http.Json;
using GoalFlowApp.Models;

namespace GoalFlowApp.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;

        // API Key for OpenWeatherMap (Weather data)
        private const string OpenWeatherKey = "e7795d994c2f8b3ee0f9ec6328eb841e";

        public ApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        /// <summary>
        /// Asynchronously fetches the current weather information for a specific city using OpenWeatherMap.
        /// </summary>
        public async Task<string> GetWeatherAsync(string city)
        {
            try
            {
                string encodedCity = Uri.EscapeDataString(city);

                string url = $"https://api.openweathermap.org/data/2.5/weather?q={encodedCity}&appid={OpenWeatherKey}&units=metric&lang=bg";

                var response = await _httpClient.GetFromJsonAsync<WeatherResponse>(url);
                if (response != null)
                {
                    return $"{response.Name}: {Math.Round(response.Main.Temp)}°C, {response.Weather[0].Description}";
                }
                return $"{city}: --";
            }
            catch
            {
                return "Времето: Офлайн";
            }
        }

        /// <summary>
        /// Asynchronously fetches the exchange rate using the open ExchangeRate-API.
        /// </summary>
        public async Task<string> GetCurrencyAsync(string currencyCode)
        {
            try
            {
                string url = $"https://open.er-api.com/v6/latest/{currencyCode}";

                var response = await _httpClient.GetFromJsonAsync<ExchangeRateApiResponse>(url);

                if (response != null && response.Rates != null && response.Rates.TryGetValue("BGN", out double bgnRate))
                {
                    return string.Format(CultureInfo.InvariantCulture, "1 {0} = {1:F2} BGN", currencyCode, bgnRate);
                }

                throw new Exception("API Error or BGN rate not found");
            }
            catch
            {
                // Fallback mechanism if the open API is down or no internet
                double fallbackRate = currencyCode switch
                {
                    "USD" => 1.68,
                    "EUR" => 1.96,
                    "GBP" => 2.30,
                    "CHF" => 2.05,
                    "TRY" => 0.05,
                    _ => 1.00
                };
                return string.Format(CultureInfo.InvariantCulture, "1 {0} = {1:F2} BGN", currencyCode, fallbackRate);
            }
        }

        /// <summary>
        /// Asynchronously fetches a random inspirational quote using DummyJSON.
        /// </summary>
        public async Task<string> GetQuoteAsync()
        {
            try
            {
                string url = "https://dummyjson.com/quotes/random";
                var response = await _httpClient.GetFromJsonAsync<DummyQuoteResponse>(url);

                if (response != null)
                    return $"\"{response.Quote}\"\n— {response.Author}";

                return "Няма връзка с цитатите.";
            }
            catch
            {
                return "\"Believe you can and you're halfway there.\"";
            }
        }
    }
}