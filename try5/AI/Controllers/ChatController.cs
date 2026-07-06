using Microsoft.AspNetCore.Mvc;
using try4.AI.Models;
using try4.AI.Services;

namespace try4.AI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChatController : ControllerBase
    {
        private readonly IChatService _chatService;

        public ChatController(IChatService chatService)
        {
            _chatService = chatService;
        }

        [HttpPost]
        public async Task<IActionResult> Chat(ChatRequest request)
        {
            var response = await _chatService.ProcessMessageAsync(request);

            return Ok(response);
        }
    }
}