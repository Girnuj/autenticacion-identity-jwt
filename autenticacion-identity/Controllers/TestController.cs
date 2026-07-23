using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace autenticacion_identity.Controllers;

[ApiController]
[Route("[controller]")]
public class TestController : ControllerBase
{
    [HttpGet("public")]
    public IActionResult Public()
    {
        return Ok(nameof(Public));
    }

    [Authorize]
    [HttpGet("authorize")]
    public IActionResult Authorize()
    {
        return Ok(nameof(Authorize));
    }
}
