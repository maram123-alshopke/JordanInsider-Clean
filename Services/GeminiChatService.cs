using System.Text;
using System.Text.Json;
using static System.Net.WebRequestMethods;

namespace JordanInsider.Services
{
    public class GeminiChatService
    {
        private readonly IConfiguration _config;
        private readonly HttpClient _http;

        public GeminiChatService(IConfiguration config, HttpClient http)
        {
            _config = config ?? throw new ArgumentNullException(nameof(config));
            _http = http ?? throw new ArgumentNullException(nameof(http));
        }

        public async Task<CommentModerationDecision> ModerateCommentAsync(string commentText, bool isVerifiedUser)
        {
            commentText ??= "";
            var text = commentText.Trim();

            if (string.IsNullOrWhiteSpace(text))
                return new CommentModerationDecision("Rejected", "Empty comment", 0);

            var apiKey = _config["Gemini:ApiKey"];

            if (string.IsNullOrWhiteSpace(apiKey))
                return new CommentModerationDecision("Pending", "AI moderation unavailable", 40);

            var model = _config["Gemini:Model"] ?? "gemini-2.5-flash";
            var url = $"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent?key={apiKey}";

            var prompt =
                "You are an AI moderation system for a travel platform.\n" +
                "Classify this comment as Approved, Pending, or Rejected.\n" +
                "Approved: respectful, authentic, useful travel feedback.\n" +
                "Pending: suspicious, vague, fake-looking, spam-like, or needs human review.\n" +
                "Rejected: abusive language, insults, hate, threats, harassment, sexual content, or spam.\n" +
                "Negative reviews are allowed if respectful and specific.\n" +
                "Return only valid JSON like this:\n" +
                "{\"status\":\"Approved\",\"reason\":\"short reason\",\"trustScore\":80}\n\n" +
                $"Verified user: {isVerifiedUser}\n" +
                $"Comment: {text}";

            var body = new
            {
                contents = new object[]
                {
                    new
                    {
                        role = "user",
                        parts = new object[]
                        {
                            new { text = prompt }
                        }
                    }
                }
            };

            try
            {
                var json = JsonSerializer.Serialize(body);
                var response = await _http.PostAsync(
                    url,
                    new StringContent(json, Encoding.UTF8, "application/json")
                );

                var responseText = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                    return new CommentModerationDecision("Pending", "AI moderation failed", 40);

                using var doc = JsonDocument.Parse(responseText);

                var aiText = doc.RootElement
                    .GetProperty("candidates")[0]
                    .GetProperty("content")
                    .GetProperty("parts")[0]
                    .GetProperty("text")
                    .GetString();

                return ParseModerationResult(aiText ?? "", isVerifiedUser);
            }
            catch
            {
                return new CommentModerationDecision("Pending", "AI moderation error", 40);
            }
        }

        private static CommentModerationDecision ParseModerationResult(string aiText, bool isVerifiedUser)
        {
            aiText = aiText.Trim();

            if (aiText.StartsWith("```"))
            {
                aiText = aiText
                    .Replace("```json", "", StringComparison.OrdinalIgnoreCase)
                    .Replace("```", "")
                    .Trim();
            }

            var start = aiText.IndexOf('{');
            var end = aiText.LastIndexOf('}');

            if (start >= 0 && end > start)
                aiText = aiText.Substring(start, end - start + 1);

            try
            {
                using var doc = JsonDocument.Parse(aiText);
                var root = doc.RootElement;

                var status = root.GetProperty("status").GetString() ?? "Pending";
                var reason = root.GetProperty("reason").GetString() ?? "Needs review";
                var trustScore = root.GetProperty("trustScore").GetInt32();

                if (status != "Approved" && status != "Pending" && status != "Rejected")
                    status = "Pending";

                trustScore = Math.Clamp(trustScore, 0, 100);

                if (isVerifiedUser && status == "Approved")
                    trustScore = Math.Min(trustScore + 10, 100);

                return new CommentModerationDecision(status, reason, trustScore);
            }
            catch
            {
                return new CommentModerationDecision("Pending", "AI response could not be read", 40);
            }
        }

        // Add this method to the GeminiChatService class to resolve CS1061
        public async Task<string> GetReplyAsync(string message)
        {
            message ??= "";
            var text = message.Trim();

            if (string.IsNullOrWhiteSpace(text))
                return "Ask me anything about Jordan trips, food, hidden gems, or drivers.";

            var apiKey = _config["Gemini:ApiKey"];

            if (string.IsNullOrWhiteSpace(apiKey))
                return LocalTravelFallback(text);

            var model = _config["Gemini:Model"] ?? "gemini-2.5-flash";
            var url = $"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent?key={apiKey}";

            var prompt =
                "You are Nashmi, a friendly AI travel guide for JordanInsider.\n" +
                "Help tourists plan trips in Jordan. Give practical, safe, friendly answers.\n" +
                "Talk about destinations, food, local captains, currency exchange, group travel, events, and travel tips when relevant.\n" +
                "Keep answers clear and useful.\n\n" +
                $"User question: {text}";

            var body = new
            {
                contents = new object[]
                {
            new
            {
                role = "user",
                parts = new object[]
                {
                    new { text = prompt }
                }
            }
                }
            };

            try
            {
                var json = JsonSerializer.Serialize(body);
                var response = await _http.PostAsync(
                    url,
                    new StringContent(json, Encoding.UTF8, "application/json")
                );

                var responseText = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                    return LocalTravelFallback(text);

                using var doc = JsonDocument.Parse(responseText);

                var aiText = doc.RootElement
                    .GetProperty("candidates")[0]
                    .GetProperty("content")
                    .GetProperty("parts")[0]
                    .GetProperty("text")
                    .GetString();

                if (string.IsNullOrWhiteSpace(aiText))
                    return LocalTravelFallback(text);

                return aiText.Trim();
            }
            catch
            {
                return LocalTravelFallback(text);
            }
        }
        private static string LocalTravelFallback(string text)
        {
            var q = text.ToLower();

            if (q.Contains("3 day") || q.Contains("3-day") || q.Contains("itinerary") || q.Contains("خطة") || q.Contains("رحلة"))
            {
                return "Here is a good 3-day Jordan plan:\n" +
                       "Day 1: Amman Citadel, Downtown, Rainbow Street, and local food.\n" +
                       "Day 2: Petra early morning, then overnight near Wadi Rum.\n" +
                       "Day 3: Wadi Rum jeep tour, then Dead Sea relaxation.\n\n" +
                       "Tell me your budget and travel style, and I can adjust it.";
            }

            if (q.Contains("mansaf") || q.Contains("منسف"))
                return "For Mansaf in Amman, look for traditional Jordanian restaurants with strong recent reviews. Go at lunch time and ask if the jameed sauce is freshly prepared.";

            if (q.Contains("waterfall") || q.Contains("شلال") || q.Contains("mujib") || q.Contains("معين"))
                return "For waterfalls and water adventures, check Wadi Mujib during the open season and Ma’in Hot Springs for a relaxing visit. Always confirm opening conditions before going.";

            if (q.Contains("driver") || q.Contains("captain") || q.Contains("سائق"))
                return "Choose a verified local captain with a high rating, clear languages, and a starting trip price that matches your budget. Share pickup location, date, and passengers before confirming.";

            return "I can help with Jordan trips, food, hidden gems, drivers, group travel, currency exchange, and travel planning. Tell me your destination, dates, and interests.";
        }
    }

    public record CommentModerationDecision(string Status, string Reason, int TrustScore);
}
