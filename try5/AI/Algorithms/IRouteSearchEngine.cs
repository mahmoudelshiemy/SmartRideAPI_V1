using try4.AI.Models;

namespace try4.AI.Algorithms
{
    public interface IRouteSearchEngine
    {
        Task<List<RouteOption>> SearchAsync(
            int fromCenterId,
            int toCenterId,
            DateTime travelDate,
            TimeOnly startAfter);
    }
}