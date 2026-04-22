using LeaveNowPredictor.Models;

namespace LeaveNowPredictor.Services;

public class RouteService : IRouteService
{
    public async Task<LeaveResponse> CalculateAsync(LeaveRequest request)
    {
        int travelMinutes = await GetTravelTimeMock();

        var departure = request.ArrivalTime.AddMinutes(-travelMinutes);

        return new LeaveResponse
        {
            TravelTimeMinutes = travelMinutes,
            RecommendedDeparture = departure,
            Status = departure < DateTime.UtcNow ? "Leave immediately!" : "On time"
        };
    }

    private Task<int> GetTravelTimeMock()
    {
        var rnd = new Random();
        return Task.FromResult(rnd.Next(20, 60));
    }
}