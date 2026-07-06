using try4.DTOs;

namespace try4.AI.DTOs
{
    public class ChatResponse
    {
        public bool Success { get; set; }

        public string Message { get; set; } = string.Empty;

        public string ChatMessage { get; set; } = string.Empty;

        public List<RouteSearchResponse> Routes { get; set; } = new();
    }
}