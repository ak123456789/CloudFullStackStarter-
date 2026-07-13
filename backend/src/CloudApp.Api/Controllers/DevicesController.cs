using Microsoft.AspNetCore.Mvc;

namespace CloudApp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DevicesController : ControllerBase
{
    // GET api/devices  — the Angular SPA calls this
    [HttpGet]
    public IActionResult Get() => Ok(new[]
    {
        new { id = 1, name = "mikrotik-edge-01", status = "online" },
        new { id = 2, name = "mikrotik-edge-02", status = "offline" }
    });
}
