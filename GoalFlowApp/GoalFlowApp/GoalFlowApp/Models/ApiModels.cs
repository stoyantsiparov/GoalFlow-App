using System.Text.Json.Serialization;

namespace GoalFlowApp.Models
{
    // --- Weather Models ---

    /// <summary>
    /// Represents the root response structure from OpenWeatherMap.
    /// </summary>
    public class WeatherResponse
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("main")]
        public MainData Main { get; set; }

        [JsonPropertyName("weather")]
        public WeatherDesc[] Weather { get; set; }
    }

    public class MainData
    {
        [JsonPropertyName("temp")]
        public double Temp { get; set; }
    }

    public class WeatherDesc
    {
        [JsonPropertyName("description")]
        public string Description { get; set; }
    }

    // --- Currency Models

    /// <summary>
    /// Represents the response structure from ExchangeRate-API for currency exchange rates.
    /// </summary>
    public class ExchangeRateApiResponse
    {
        [JsonPropertyName("rates")]
        public Dictionary<string, double> Rates { get; set; }
    }

    // --- Quote Models ---

    /// <summary>
    /// Represents the response structure from DummyJSON for quotes.
    /// </summary>
    public class DummyQuoteResponse
    {
        [JsonPropertyName("quote")]
        public string Quote { get; set; }

        [JsonPropertyName("author")]
        public string Author { get; set; }
    }
}