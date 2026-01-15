using Microsoft.AspNetCore.Identity;
using Schulnetz.Shared.DTO.Auth;
using SchulnetzAPI.DataAccess.Model;
using SchulnetzAPI.DataAccess.Repository.Abstract;
using SchulnetzAPI.Services.Service.Abstract;

namespace SchulnetzAPI.Services.Service;

/// <summary>
/// public: AuthService
/// - Login → JWT Token
/// - Teacher Registration via Invite-Code
/// - Teacher Invite erstellen (nur Prorektor / Admin)
/// </summary>
public class AuthService : IAuthService
{
    private readonly IJwtTokenService _jwt;

    private readonly ITeacherRepository _teacherRepo;
    private readonly IUserAccountRepository _userRepo;
    private readonly ITeacherInviteRepository _inviteRepo;
    private readonly IVicePrincipalRepository _vpRepo;

    // public: Hasher aus ASP.NET Core (kein extra NuGet nötig)
    private readonly PasswordHasher<UserAccount> _pwHasher = new();

    public AuthService(
        IJwtTokenService jwt,
        ITeacherRepository teacherRepo,
        IUserAccountRepository userRepo,
        ITeacherInviteRepository inviteRepo,
        IVicePrincipalRepository vpRepo)
    {
        _jwt = jwt;
        _teacherRepo = teacherRepo;
        _userRepo = userRepo;
        _inviteRepo = inviteRepo;
        _vpRepo = vpRepo;
    }

    /// <summary>
    /// public: Login
    /// Prüft Credentials und gibt JWT zurück.
    /// NEU: teacher_id / viceprincipal_id werden im Token gesetzt.
    /// </summary>
    public LoginResponseDto? VerifyCredentials(LoginRequestDto loginReq)
    {
        if (string.IsNullOrWhiteSpace(loginReq.Email) || string.IsNullOrWhiteSpace(loginReq.Password))
            return null;

        var email = loginReq.Email.Trim();

        var account = _userRepo.GetByEmail(email);
        if (account == null) return null;

        var res = _pwHasher.VerifyHashedPassword(account, account.PasswordHash, loginReq.Password);
        if (res == PasswordVerificationResult.Failed) return null;

        // NEU: IDs im Token mitgeben, damit Frontend NICHT sub missbrauchen muss
        var token = _jwt.CreateToken(
            userAccountId: account.Id,
            email: account.Email,
            role: account.Role,
            teacherId: account.TeacherId,
            vicePrincipalId: account.VicePrincipalId
        );

        return new LoginResponseDto { Token = token };
    }

    /// <summary>
    /// public: Teacher Registration via Invite-Code
    /// </summary>
    public bool RegisterTeacher(RegisterTeacherRequestDto dto)
    {
        if (dto == null) return false;
        if (string.IsNullOrWhiteSpace(dto.Email) ||
            string.IsNullOrWhiteSpace(dto.Password) ||
            string.IsNullOrWhiteSpace(dto.InviteCode) ||
            string.IsNullOrWhiteSpace(dto.Firstname) ||
            string.IsNullOrWhiteSpace(dto.Lastname))
            return false;

        var email = dto.Email.Trim();

        // Teacher muss existieren (Whitelist)
        var teacher = _teacherRepo.GetByEmail(email);
        if (teacher == null) return false;

        // Name muss matchen (damit nicht irgendwer nur mit Email registriert)
        if (!teacher.Firstname.Equals(dto.Firstname.Trim(), StringComparison.OrdinalIgnoreCase)) return false;
        if (!teacher.Lastname.Equals(dto.Lastname.Trim(), StringComparison.OrdinalIgnoreCase)) return false;

        // Invite prüfen
        var invite = _inviteRepo.GetByEmail(email);
        if (invite == null) return false;
        if (invite.UsedAt != null) return false;
        if (invite.ExpiresAt < DateTime.UtcNow) return false;

        // Invite-Code Hash prüfen
        var temp = new UserAccount { Email = email };
        var inviteCheck = _pwHasher.VerifyHashedPassword(temp, invite.CodeHash, dto.InviteCode.Trim());
        if (inviteCheck == PasswordVerificationResult.Failed) return false;

        // Email darf noch nicht registriert sein
        if (_userRepo.ExistsByEmail(email)) return false;

        // UserAccount erstellen
        var account = new UserAccount
        {
            Email = email,
            Role = "Teacher",
            TeacherId = teacher.Id
        };

        account.PasswordHash = _pwHasher.HashPassword(account, dto.Password);

        _userRepo.Add(account);

        // Invite als benutzt markieren
        invite.UsedAt = DateTime.UtcNow;
        _inviteRepo.Update(invite);

        _userRepo.Save();
        _inviteRepo.Save();

        return true;
    }

    /// <summary>
    /// public: Invite-Code generieren/erneuern.
    /// </summary>
    public CreateTeacherInviteResponseDto? CreateTeacherInvite(CreateTeacherInviteRequestDto dto)
    {
        if (dto == null) return null;
        if (string.IsNullOrWhiteSpace(dto.Email)) return null;
        if (dto.ExpiresInHours <= 0) return null;

        var email = dto.Email.Trim();

        // Teacher muss existieren
        var teacher = _teacherRepo.GetByEmail(email);
        if (teacher == null) return null;

        // Code erzeugen & hashen
        var inviteCode = GenerateInviteCode();
        var temp = new UserAccount { Email = email };
        var codeHash = _pwHasher.HashPassword(temp, inviteCode);

        var expiresAt = DateTime.UtcNow.AddHours(dto.ExpiresInHours);

        // Upsert
        var existing = _inviteRepo.GetByEmail(email);
        if (existing == null)
        {
            _inviteRepo.Add(new TeacherInvite
            {
                Email = email,
                CodeHash = codeHash,
                ExpiresAt = expiresAt,
                UsedAt = null,
                CreatedAt = DateTime.UtcNow
            });
        }
        else
        {
            existing.CodeHash = codeHash;
            existing.ExpiresAt = expiresAt;
            existing.UsedAt = null;
            _inviteRepo.Update(existing);
        }

        _inviteRepo.Save();

        // Klartext-Code nur einmal zurückgeben (UI zeigt/verschickt ihn)
        return new CreateTeacherInviteResponseDto
        {
            Email = email,
            InviteCode = inviteCode,
            ExpiresAt = expiresAt
        };
    }

    // public: Invite-Code generator (kein I/O, deterministic format)
    private static string GenerateInviteCode()
    {
        const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
        var rnd = Random.Shared;
        string Part() => new string(Enumerable.Range(0, 4).Select(_ => chars[rnd.Next(chars.Length)]).ToArray());
        return $"{Part()}-{Part()}";
    }
}
