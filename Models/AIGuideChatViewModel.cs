using Microsoft.AspNetCore.Mvc;

namespace JordanInsider.Models
{
    public class AIGuideChatViewModel
    {
        public string? Input { get; set; }
        public string? Response { get; set; }
        public bool ShowResponse => !string.IsNullOrWhiteSpace(Response);
    }
}
