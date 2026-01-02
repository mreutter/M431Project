using Schulnetz.Shared.DTO.Auth;
using SchulnetzAPI.Services.Service.Abstract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SchulnetzAPI.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService) => _authService = authService;

    [HttpPost]
    public ActionResult<LoginResponseDto?> Login(LoginRequestDto loginReq)
    {
        var loginRes = _authService.VerifyCredentials(loginReq);
        return loginRes == null ? Unauthorized() : Ok(loginRes);
    }

    // NEU: Teacher Registrierung
    [HttpPost("RegisterTeacher")]
    public IActionResult RegisterTeacher([FromBody] RegisterTeacherRequestDto dto)
        => _authService.RegisterTeacher(dto) ? Ok() : BadRequest("Registration failed.");

    //  NEU: Invite erstellen (nur VicePrincipal)
    [Authorize(Roles = "VicePrincipal")]
    [HttpPost("InviteTeacher")]
    public ActionResult<CreateTeacherInviteResponseDto> InviteTeacher([FromBody] CreateTeacherInviteRequestDto dto)
    {

        var res = _authService.CreateTeacherInvite(dto);
        return res == null ? NotFound("Teacher not found") : Ok(res);
    }
}
