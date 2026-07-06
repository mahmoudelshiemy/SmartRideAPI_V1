using try4.DTOs;
using try4.AI.Services;
namespace try4.AI.Services
{
    public class ChatMessageBuilder : IChatMessageBuilder
    {
        public string Build(List<RouteSearchResponse> routes)
        {
            if (!routes.Any())
                return "لم أتمكن من العثور على أي رحلة.";

            var best = routes.First();

            var firstStep = best.Steps.First();
            var lastStep = best.Steps.Last();

            string message =
                $"وجدت لك أفضل مسار من {firstStep.FromCenter} إلى {lastStep.ToCenter}.";

            message += Environment.NewLine;

            if (best.TransferCount == 0)
            {
                message += "الرحلة مباشرة بدون أي تحويل.";
            }
            else
            {
                message += $"يوجد {best.TransferCount} تحويل.";
            }

            message += Environment.NewLine;

            message += $"موعد المغادرة: {firstStep.DepartureTime:HH\\:mm}";

            message += Environment.NewLine;

            message += $"موعد الوصول: {best.ArrivalDateTime:HH:mm}";

            message += Environment.NewLine;

            message += $"مدة الرحلة: {best.TotalTravelTime:hh\\:mm}";

            message += Environment.NewLine;

            message += $"إجمالي التكلفة: {best.TotalPrice} جنيه.";
            return message;
        }
    }
}