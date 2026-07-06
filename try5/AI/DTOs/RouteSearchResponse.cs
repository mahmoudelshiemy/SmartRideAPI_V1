namespace try4.DTOs
{
    public class RouteSearchResponse
    {
        public int TransferCount { get; set; }

        public TimeSpan TotalTravelTime { get; set; }

        public DateTime ArrivalDateTime { get; set; }

        public double TotalPrice { get; set; }

        public List<RouteStepResponse> Steps { get; set; } = new();
    }
}