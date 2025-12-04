using SchulnetzAPI.Services.DTO;

namespace SchulnetzAPI.Services.Service;

public interface IAuthService
{
    //Comment
    public LoginResponseDto? VerifyUsername(LoginRequestDto loginReq);
}
