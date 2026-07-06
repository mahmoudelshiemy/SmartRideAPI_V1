using try4.Models;

namespace try4.AI.Services
{
    public interface IConnectionProvider
    {
        Task<List<Trip>> GetAvailableTripsAsync(
            int currentCenterId,
            DateTime travelDate,
            TimeOnly earliestDeparture);
    }
}