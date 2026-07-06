//using Microsoft.AspNetCore.Mvc;
//using try4.AI.Models;
//using try4.AI.Services;

//namespace try4.AI.Controllers
//{
//    [ApiController]
//    [Route("api/[controller]")]
//    public class NlpTestController : ControllerBase
//    {
//        private readonly INlpClient _nlpClient;

//        public NlpTestController(INlpClient nlpClient)
//        {
//            _nlpClient = nlpClient;
//        }

//        [HttpPost]
//        public async Task<IActionResult> Parse(ChatRequest request)
//        {
//            var result = await _nlpClient.ParseAsync(request.Message);

//            return Ok(result);
//        }
//    }
//}