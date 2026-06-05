namespace JordanInsider.Models;

public class CurrencyExchangeOffice
{
    public int CurrencyExchangeOfficeId { get; set; }
    public string Name { get; set; } = "";
    public string Area { get; set; } = "";
    public string Address { get; set; } = "";
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public decimal Rating { get; set; }
    public string WorkingHours { get; set; } = "";
    public bool IsOpenNow { get; set; }
    public string BaseCurrency { get; set; } = "USD";
    public string TargetCurrency { get; set; } = "JOD";
    public decimal ExchangeRate { get; set; }
    public decimal ReliabilityScore { get; set; }
    public string RateSource { get; set; } = "";
    public DateTime RateUpdatedAt { get; set; } = DateTime.Now;
    public string? PhoneNumber { get; set; }
    public string? MapUrl { get; set; }
}