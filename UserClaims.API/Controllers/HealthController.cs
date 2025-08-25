using Microsoft.AspNetCore.Mvc;

namespace UserClaims.API.Controllers;

[Route("api/[controller]/[action]")]
[ApiController]
public class HealthController : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<string>> Test()
    {
        return "Api is running";
    }
}