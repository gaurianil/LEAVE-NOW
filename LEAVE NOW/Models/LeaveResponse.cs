namespace LeaveNowPredictor.Models;

public class LeaveResponse
{
    public int TravelTimeMinutes { get; set; }
    public DateTime RecommendedDeparture { get; set; }
    public string Status { get; set; } = "";
}