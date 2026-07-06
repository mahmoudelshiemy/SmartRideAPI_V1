using try4.AI.Models;
using try4.DTOs;

namespace try4.AI.Mappers
{
    public static class RouteMapper
    {
        public static List<RouteSearchResponse> ToResponses(List<RouteOption> routes)
        {
            return routes.Select(route => new RouteSearchResponse
            {
                TransferCount = route.TransferCount,

                TotalTravelTime = route.TotalTravelTime,

                ArrivalDateTime = route.ArrivalDateTime,

                TotalPrice = route.TotalPrice,

                Steps = route.Steps.Select(step => new RouteStepResponse
                {
                    FromCenter = step.Trip.FromCenter.Name,

                    ToCenter = step.Trip.ToCenter.Name,

                    RoadType = step.Trip.Rout.RoadType,

                    DepartureTime = step.Trip.DepartureTime,

                    ArrivalTime = step.ArrivalDateTime,

                    Price = step.Trip.TripPrice

                }).ToList()

            }).ToList();
        }
    }
}