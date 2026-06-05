using Microsoft.AspNetCore.Mvc;
using JordanInsider.Services;

namespace JordanInsider.Controllers;

public class AIGuideController : Controller
{
    private readonly GeminiChatService _ai;

    public AIGuideController(GeminiChatService ai)
    {
        _ai = ai;
    }

    [HttpGet]
    public IActionResult Index() => View();

    [HttpPost]
    public async Task<IActionResult> Send([FromBody] ChatRequest req)
    {
        if (req == null || string.IsNullOrWhiteSpace(req.Message))
            return BadRequest(new { reply = "Please write a message." });

        var reply = await _ai.GetReplyAsync(req.Message);
        return Ok(new { reply });
    }

    public class ChatRequest
    {
        public string Message { get; set; } = "";
    }
}
