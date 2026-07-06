namespace try4.AI.Models
{
    public class RouteOption
    {
        public List<TripStep> Steps { get; set; } = new();

        public int TransferCount { get; set; }

        public TimeSpan TotalTravelTime { get; set; }

        public DateTime ArrivalDateTime { get; set; }

        public double TotalPrice { get; set; }
    }
}