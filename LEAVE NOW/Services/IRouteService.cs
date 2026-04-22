using LeaveNowPredictor.Models;

namespace LeaveNowPredictor.Services;

public interface IRouteService
{
    Task<LeaveResponse> CalculateAsync(LeaveRequest request);
}