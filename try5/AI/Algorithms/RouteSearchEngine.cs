using try4.AI.Models;
using try4.AI.Services;
using try4.Models;

namespace try4.AI.Algorithms
{
    public class RouteSearchEngine : IRouteSearchEngine
    {
        private readonly IConnectionProvider _connectionProvider;

        public RouteSearchEngine(IConnectionProvider connectionProvider)
        {
            _connectionProvider = connectionProvider;
        }

        public async Task<List<RouteOption>> SearchAsync(
            int fromCenterId,
            int toCenterId,
            DateTime travelDate,
            TimeOnly startAfter)
        {
            var results = new List<RouteOption>();

            DateTime startDateTime = travelDate.Date.Add(startAfter.ToTimeSpan());

            await FindAllRoutesAsync(
                currentCenterId: fromCenterId,
                destinationCenterId: toCenterId,
                currentDateTime: startDateTime,
                currentPath: new List<Trip>(),
                visitedCenters: new HashSet<int>(),
                results: results);

            return results;
        }

        private async Task<List<Trip>> GetNextTrips(
            int currentCenterId,
            DateTime travelDate,
            TimeOnly currentTime)
        {
            return await _connectionProvider.GetAvailableTripsAsync(
                currentCenterId,
                travelDate,
                currentTime);
        }

        

        private async Task FindAllRoutesAsync(
    int currentCenterId,
    int destinationCenterId,
    DateTime currentDateTime,
    List<Trip> currentPath,
    HashSet<int> visitedCenters,
    List<RouteOption> results)
        {
            // وصلنا للوجهة
            if (currentCenterId == destinationCenterId)
            {
                results.Add(BuildRouteOption(currentPath));
                return;
            }

            visitedCenters.Add(currentCenterId);

            var availableTrips = await GetNextTrips(
                currentCenterId,
                currentDateTime,
                TimeOnly.FromDateTime(currentDateTime));

            foreach (var trip in availableTrips)
            {
                // منع الـ Loop
                if (visitedCenters.Contains(trip.ToCenterId))
                    continue;

                currentPath.Add(trip);

                DateTime arrivalDateTime =
                    trip.DepartureDate!.Value.Date
                    .Add(trip.DepartureTime.ToTimeSpan())
                    .AddMinutes(trip.Rout.DurationMinutes);

                await FindAllRoutesAsync(
                    currentCenterId: trip.ToCenterId,
                    destinationCenterId: destinationCenterId,
                    currentDateTime: arrivalDateTime,
                    currentPath: currentPath,
                    visitedCenters: visitedCenters,
                    results: results);

                // Backtracking
                currentPath.RemoveAt(currentPath.Count - 1);
            }

            visitedCenters.Remove(currentCenterId);
        }
        private RouteOption BuildRouteOption(List<Trip> trips)
        {
            var route = new RouteOption();

            if (trips.Count == 0)
                  return route;
             
            foreach (var trip in trips)
            {
                var arrival = trip.DepartureDate!.Value.Date
                    .Add(trip.DepartureTime.ToTimeSpan())
                    .AddMinutes(trip.Rout.DurationMinutes);

                route.Steps.Add(new TripStep
                {
                    Trip = trip,
                    ArrivalDateTime = arrival
                });
            }

            route.TransferCount = Math.Max(0, trips.Count - 1);

            var firstTrip = trips.First();
            var lastStep = route.Steps.Last();

            var departure = firstTrip.DepartureDate!.Value.Date
                .Add(firstTrip.DepartureTime.ToTimeSpan());

            route.ArrivalDateTime = lastStep.ArrivalDateTime;

            route.TotalTravelTime =
                route.ArrivalDateTime - departure;
            route.TotalPrice = trips.Sum(t => t.TripPrice);
            return route;
        }
        //private const int MaxWaitingMinutes = 120;
    }
}