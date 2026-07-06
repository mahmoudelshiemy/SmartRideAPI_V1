using try4.AI.Models;

namespace try4.AI.Services
{
    public interface INlpClient
    {
        Task<ChatIntent> ParseAsync(string message);
    }
}