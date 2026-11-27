using Microsoft.AspNetCore.Mvc;

namespace HRPayPro.Api.Controllers;

[ApiController]
[Route("api/health")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok("HRPay Pro Backend is running!");
    }
}