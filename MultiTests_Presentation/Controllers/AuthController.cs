using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MultiTests_Application.CQRS.Command.Register;
using MultiTests_Application.CQRS.Query.Login;
using MultiTests_Application.Interfaces;
using MultiTests_Domain.Requests.Auth;

namespace MultiTests_Presentation.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController(IDispatcher dispatcher) : ControllerBase
{
    [HttpPost("users")]
    public async Task<IActionResult> Register([FromBody] AuthRequest request)
    {
        var response = await dispatcher.Send(new RegisterCommand(request));
        return Ok(response);             
    }
    [HttpPost("session")]
    public async Task<IActionResult> Login([FromBody] AuthRequest request)
    {
        var response = await dispatcher.Send(new LoginQuery(request));
        return Ok(response);
    }
}
