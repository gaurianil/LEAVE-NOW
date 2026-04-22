namespace LeaveNowPredictor.Models;

public class LeaveRequest
{
    public string Source { get; set; } = "";
    public string Destination { get; set; } = "";
    public DateTime ArrivalTime { get; set; }
}