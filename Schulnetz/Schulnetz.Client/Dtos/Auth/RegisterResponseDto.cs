// Dtos/Auth/RegisterResponseDto.cs
using System;

namespace Schulnetz.Client.Dtos.Auth
{
    /// <summary>
    /// Antwort des Backends auf die Registrierung.
    /// </summary>
    public class RegisterResponseDto
    {
        /// <summary>
        /// True, wenn die Registrierung angenommen wurde
        /// und ein Bestätigungslink / -code verschickt wurde.
        /// </summary>
        public bool IsSuccessful { get; set; }

        /// <summary>
        /// Optional: Nachricht des Servers (z.B. "Bitte prüfen Sie Ihre E-Mails").
        /// </summary>
        public string Message { get; set; } = string.Empty;
    }
}
