using Schulnetz.Shared.DTO;

namespace SchulnetzAPI.Services.Service;

public interface IAuthService
{
    //Comment
    public LoginResponseDto? VerifyCredentials(LoginRequestDto loginReq);
}
