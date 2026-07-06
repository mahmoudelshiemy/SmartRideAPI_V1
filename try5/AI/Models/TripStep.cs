using try4.Models;

namespace try4.AI.Models
{
    public class TripStep
    {
        public Trip Trip { get; set; } = null!;

        public DateTime ArrivalDateTime { get; set; }
    }
}