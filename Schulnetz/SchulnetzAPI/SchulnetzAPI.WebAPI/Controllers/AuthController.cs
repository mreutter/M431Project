/*using SchulnetzAPI.WebAPI.DTO;
using SchulnetzAPI.WebAPI.Service; //Folder names
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SchulnetzAPI.WebAPI.Controllers; //Controller Folder name

[ApiController]
[Route("api/[controller]")] // Custom route
public class AuthController : ControllerBase //Custom Controller Auth 
{
    private readonly IAuthService _authService;
    
    /// <summary>
    /// Constructor to enable the dependency injection of <see cref="AuthService"/>.
    /// </summary>
    /// <param name="authService">The reference to the AuthService.</param>
    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost]
    public ActionResult<LoginResponseDto?> Login(LoginRequestDto loginReq) // Custom dto
    {
        LoginResponseDto? loginRes = _authService.VerifyEmail(loginReq); //Custom verify handling
        return loginRes == null ? Unauthorized() : Ok(loginRes);
    }
}
*/