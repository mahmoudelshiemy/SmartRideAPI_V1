using try4.AI.Mappers;
using try4.AI.DTOs;
using try4.AI.Models;
using try4.AI.Algorithms;

namespace try4.AI.Services
{
    public class ChatService : IChatService
    {
        private readonly INlpClient _nlpClient;
        private readonly IRouteSearchEngine _routeSearchEngine;
        private readonly IRouteRankingService _routeRankingService;
        private readonly IChatMessageBuilder _chatMessageBuilder;

        public ChatService(
    INlpClient nlpClient,
    IRouteSearchEngine routeSearchEngine,
    IRouteRankingService routeRankingService,
    IChatMessageBuilder chatMessageBuilder)
        {
            _nlpClient = nlpClient;
            _routeSearchEngine = routeSearchEngine;
            _routeRankingService = routeRankingService;
            _chatMessageBuilder = chatMessageBuilder;
        }

        public async Task<ChatResponse> ProcessMessageAsync(ChatRequest request)
        {
            
            var intent = await _nlpClient.ParseAsync(request.Message);


            if (!intent.Success)
            {
                return new ChatResponse
                {
                    Success = false,
                    Message = string.IsNullOrWhiteSpace(intent.ErrorMessage)
                        ? "تعذر فهم الرسالة."
                        : intent.ErrorMessage
                };
            }

            if (intent.FromCenterId == null || intent.ToCenterId == null)
            {
                return new ChatResponse
                {
                    Success = false,
                    Message = "لم أتمكن من تحديد نقطة البداية أو الوجهة."
                };
            }

            var travelDate = intent.TravelDate ?? DateTime.Today;
            var departureAfter = intent.DepartureAfter ?? TimeOnly.MinValue;


            var routes = await _routeSearchEngine.SearchAsync(
                intent.FromCenterId.Value,
                intent.ToCenterId.Value,
                travelDate,
                departureAfter);

            var rankedRoutes = _routeRankingService.RankRoutes(routes);

            if (!rankedRoutes.Any())
            {
                return new ChatResponse
                {
                    Success = false,
                    Message = "لم يتم العثور على رحلات مطابقة."
                };
            }

            var responseRoutes = RouteMapper.ToResponses(rankedRoutes);

            var chatMessage = _chatMessageBuilder.Build(responseRoutes);
            Console.WriteLine($"ChatService => [{chatMessage}]");
            return new ChatResponse
            {
                Success = true,
                Message = $"تم العثور على {responseRoutes.Count} مسار مناسب.",
                ChatMessage = chatMessage,
                Routes = responseRoutes
            };
        }
    }
}
