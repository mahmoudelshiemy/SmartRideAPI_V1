using try4.DTOs;

namespace try4.AI.Services
{
    public interface IChatMessageBuilder
    {
        string Build(List<RouteSearchResponse> routes);
    }
}