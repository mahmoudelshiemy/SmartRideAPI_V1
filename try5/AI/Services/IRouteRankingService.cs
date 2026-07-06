using try4.AI.Models;

namespace try4.AI.Services
{
    public interface IRouteRankingService
    {
        List<RouteOption> RankRoutes(List<RouteOption> routes);
    }
}