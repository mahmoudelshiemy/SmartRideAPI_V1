using System.Text.Json.Serialization;

namespace try4.AI.Models
{
    public class NlpParseResponse
    {
        [JsonPropertyName("from_center")]
        public NlpCenterDto? FromCenter { get; set; }

        [JsonPropertyName("to_center")]
        public NlpCenterDto? ToCenter { get; set; }

        [JsonPropertyName("travel_date")]
        public DateTime? TravelDate { get; set; }

        [JsonPropertyName("departure_after")]
        public TimeOnly? DepartureAfter { get; set; }

        [JsonPropertyName("errors")]
        public List<string> Errors { get; set; } = new();
    }
}