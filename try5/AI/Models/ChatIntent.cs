namespace try4.AI.Models
{
    public class ChatIntent
    {
        public bool Success { get; set; }

        public string Intent { get; set; } = "RouteSearch";

        public int? FromCenterId { get; set; }

        public string? FromCenterName { get; set; }

        public int? ToCenterId { get; set; }

        public string? ToCenterName { get; set; }

        public DateTime? TravelDate { get; set; }

        public TimeOnly? DepartureAfter { get; set; }

        public List<string> Errors { get; set; } = new();

        public string ErrorMessage { get; set; } = string.Empty;
    }
}