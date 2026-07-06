using try4.AI.Models;

namespace try4.AI.Services
{
    public class RouteRankingService : IRouteRankingService
    {
        public List<RouteOption> RankRoutes(List<RouteOption> routes)
        {
            return routes

                // أقل تحويلات
                .OrderBy(r => r.TransferCount)

                // أقل زمن رحلة
                .ThenBy(r => r.TotalTravelTime)

                // أقرب وصول
                .ThenBy(r => r.ArrivalDateTime)

                // أقل سعر
                .ThenBy(r => r.TotalPrice)

                .ToList();
        }
    }
}