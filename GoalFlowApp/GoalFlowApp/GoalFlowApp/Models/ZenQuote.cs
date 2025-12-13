using System.Text.Json.Serialization;

namespace GoalFlowApp.Models
{
    public class ZenQuote
    {
        [JsonPropertyName("q")]
        public string Text { get; set; }

        [JsonPropertyName("a")]
        public string Author { get; set; }
    }
}
