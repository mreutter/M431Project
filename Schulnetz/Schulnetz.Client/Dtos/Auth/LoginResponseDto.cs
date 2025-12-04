// Dtos/Auth/LoginResponseDto.cs
using System;

namespace Schulnetz.Client.Dtos.Auth
{
    /// <summary>
    /// Antwort des Backends auf den Login-Versuch.
    /// </summary>
    public class LoginResponseDto
    {
        /// <summary>
        /// True, wenn Email+Passwort korrekt waren und ggf.
        /// ein 2FA-Code verschickt wurde.
        /// False, wenn die Kombination ungültig ist.
        /// </summary>
        public bool IsSuccessful { get; set; }

        /// <summary>
        /// Optional: Nachricht des Servers (z.B. "2FA-Code wurde gesendet").
        /// </summary>
        public string Message { get; set; } = string.Empty;
    }
}
