namespace SchulnetzAPI.Services.Service.Abstract;

/// <summary>
/// public: Erstellt JWT Tokens.
/// Enthält Standard-Claims:
/// - sub (UserAccountId)
/// - email
/// - role
///
/// Erweiterung (NEU):
/// - teacher_id (wenn Role=Teacher)
/// - viceprincipal_id (wenn Role=VicePrincipal)
/// </summary>
public interface IJwtTokenService
{
    /// <summary>
    /// public: Erstellt ein signiertes JWT Token.
    /// </summary>
    string CreateToken(
        int userAccountId,
        string email,
        string role,
        int? teacherId = null,
        int? vicePrincipalId = null
    );
}
