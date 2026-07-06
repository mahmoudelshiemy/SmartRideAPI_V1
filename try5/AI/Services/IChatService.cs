using try4.AI.Models;
using try4.AI.DTOs;

namespace try4.AI.Services
{
    public interface IChatService
    {
        Task<ChatResponse> ProcessMessageAsync(ChatRequest request);
    }
}