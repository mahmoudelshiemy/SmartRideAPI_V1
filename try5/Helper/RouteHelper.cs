using try4.Models;

namespace try4.Helpers
{
    public static class RouteHelper
    {
        // CenterId = 6 هو مركز المنيا (حسب seed data في MyDbContext)
        private const int MinyaCenterId = 6;

        public static bool IsAllowedRoute(int fromCenter, int toCenter)
        {
            if (fromCenter == toCenter)
                return false;

            // الطريق السريع: بين المراكز المتجاورة
            if (Math.Abs(fromCenter - toCenter) == 1)
                return true;

            // الطريق الدائري: أي مركز مع المنيا
            if (fromCenter == MinyaCenterId || toCenter == MinyaCenterId)
                return true;

            return false;
        }

        public static string GetRoadType(int fromCenter, int toCenter)
        {
            if (Math.Abs(fromCenter - toCenter) == 1)
                return "Fast";

            return "Ring";
        }
    }
}
