// Dtos/Auth/LoginDto.cs
using System;

namespace Schulnetz.Client.Dtos.Auth
{
    /// <summary>
    /// Daten, die der Benutzer beim Login eingibt.
    /// Email und Passwort werden an das Backend gesendet.
    /// </summary>
    public class LoginDto
    {
        /// <summary>
        /// E-Mail-Adresse des Benutzers.
        /// </summary>
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Passwort in Klartext (wird nur zum Login gesendet,
        /// nicht im Frontend gespeichert).
        /// </summary>
        public string Password { get; set; } = string.Empty;
    }
}
