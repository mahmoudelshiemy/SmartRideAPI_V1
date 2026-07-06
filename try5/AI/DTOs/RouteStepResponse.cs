namespace try4.DTOs
{
    public class RouteStepResponse
    {
        public string FromCenter { get; set; } = string.Empty;

        public string ToCenter { get; set; } = string.Empty;

        public string RoadType { get; set; } = string.Empty;

        public TimeOnly DepartureTime { get; set; }

        public DateTime ArrivalTime { get; set; }

        public double Price { get; set; }
    }
}