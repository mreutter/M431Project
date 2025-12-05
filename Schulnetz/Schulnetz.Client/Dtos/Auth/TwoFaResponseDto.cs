// Dtos/Auth/TwoFaResponseDto.cs
using System;

namespace Schulnetz.Client.Dtos.Auth
{
    /// <summary>
    /// Antwort des Backends auf den 2FA-Check.
    /// </summary>
    public class TwoFaResponseDto
    {
        /// <summary>
        /// True, wenn der eingegebene 2FA-Code korrekt war.
        /// </summary>
        public bool IsSuccessful { get; set; }

        /// <summary>
        /// Authentifizierungs-Token (z.B. JWT), das bei
        /// erfolgreichem Login zurückgegeben wird.
        /// </summary>
        public string Token { get; set; } = string.Empty;

        /// <summary>
        /// Optional: Nachricht des Servers.
        /// </summary>
        public string Message { get; set; } = string.Empty;
    }
}
