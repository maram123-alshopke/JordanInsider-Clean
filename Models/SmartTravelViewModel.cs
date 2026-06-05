namespace JordanInsider.Models;

public class SmartTravelViewModel
{
    public List<GroupTripSuggestion> GroupTrips { get; set; } = new();
    public List<ExchangeOfficeSuggestion> ExchangeLocations { get; set; } = new();
    public List<string> RankingFactors { get; set; } = new();
}

public record GroupTripSuggestion(string Title, string Interests, string Destination, string Source, int MatchScore);

public record ExchangeOfficeSuggestion(string Name, string Area, string Distance, string Hours, decimal Rating, string Rate);