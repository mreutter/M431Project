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
        /// Rolle der aktuell angemeldeten Person (z. B. "Teacher" oder "Admin").
        /// </summary>
        public string Role { get; private set; } = string.Empty;


        /// <summary>
        /// Optional: Nachricht des Servers.
        /// </summary>
        public string Message { get; set; } = string.Empty;
        public int PersonId { get; internal set; }
    }
}
