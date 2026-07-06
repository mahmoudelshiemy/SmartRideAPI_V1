using System.Text.Json.Serialization;

namespace try4.AI.Models
{
    public class NlpCenterDto
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;
    }
}