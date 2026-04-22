using Microsoft.AspNetCore.Mvc;
using LeaveNowPredictor.Models;
using LeaveNowPredictor.Services;

namespace LeaveNowPredictor.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LeaveController : ControllerBase
{
    private readonly IRouteService _service;

    public LeaveController(IRouteService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Calculate(LeaveRequest request)
    {
        var result = await _service.CalculateAsync(request);
        return Ok(result);
    }
}