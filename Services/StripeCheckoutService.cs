using System.Text.Json;
using JordanInsider.Models;

namespace JordanInsider.Services;

public class StripeCheckoutService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public StripeCheckoutService(HttpClient httpClient, IConfiguration configuration, IHttpContextAccessor httpContextAccessor)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<string> CreateBookingCheckoutUrlAsync(BookingRequests booking)
    {
        if (booking.DepositStatus == "Paid")
            throw new InvalidOperationException("This booking is already paid.");

        var secretKey = _configuration["Stripe:SecretKey"];
        if (string.IsNullOrWhiteSpace(secretKey) || secretKey.Contains("PUT_", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Stripe secret key is missing. Add Stripe:SecretKey in appsettings.json.");

        var request = _httpContextAccessor.HttpContext?.Request;
        var baseUrl = request == null
            ? _configuration["App:BaseUrl"] ?? "https://localhost:5001"
            : $"{request.Scheme}://{request.Host}";

        var currency = _configuration["Stripe:Currency"] ?? "jod";
        var amountMultiplier = int.TryParse(_configuration["Stripe:AmountMultiplier"], out var parsed)
            ? parsed
            : 1000;

        var amountToPay = booking.DepositAmount + booking.PlatformCommission;
        if (amountToPay <= 0)
            throw new InvalidOperationException("Booking payment amount must be greater than zero.");

        var unitAmount = Convert.ToInt64(Math.Round(amountToPay * amountMultiplier, 0));

        using var requestMessage = new HttpRequestMessage(HttpMethod.Post, "https://api.stripe.com/v1/checkout/sessions");
        requestMessage.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", secretKey);

        var form = new Dictionary<string, string>
        {
            ["mode"] = "payment",
            ["payment_method_types[0]"] = "card",
            ["success_url"] = $"{baseUrl}/Payments/Success?bookingId={booking.BookingRequestId}&session_id={{CHECKOUT_SESSION_ID}}",
            ["cancel_url"] = $"{baseUrl}/BookingRequests/Details/{booking.BookingRequestId}",
            ["client_reference_id"] = booking.BookingRequestId.ToString(),
            ["metadata[bookingRequestId]"] = booking.BookingRequestId.ToString(),
            ["line_items[0][quantity]"] = "1",
            ["line_items[0][price_data][currency]"] = currency,
            ["line_items[0][price_data][unit_amount]"] = unitAmount.ToString(),
            ["line_items[0][price_data][product_data][name]"] = $"JordanInsider booking #{booking.BookingRequestId}",
            ["line_items[0][price_data][product_data][description]"] = $"Deposit {booking.DepositAmount:0.00} + commission {booking.PlatformCommission:0.00}"
        };

        requestMessage.Content = new FormUrlEncodedContent(form);

        var response = await _httpClient.SendAsync(requestMessage);
        var responseBody = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
            throw new InvalidOperationException("Stripe Checkout error: " + responseBody);

        using var json = JsonDocument.Parse(responseBody);
        return json.RootElement.GetProperty("url").GetString()
            ?? throw new InvalidOperationException("Stripe did not return a checkout URL.");
    }
}