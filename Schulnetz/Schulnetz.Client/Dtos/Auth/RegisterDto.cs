// Dtos/Auth/RegisterDto.cs
using System;

namespace Schulnetz.Client.Dtos.Auth
{
    /// <summary>
    /// Daten für die Registrierung.
    /// In deinem Diagramm nur die E-Mail-Adresse.
    /// </summary>
    public class RegisterDto
    {
        /// <summary>
        /// E-Mail-Adresse, auf die ein Verifikationslink
        /// oder -Code gesendet wird.
        /// </summary>
        public string Email { get; set; } = string.Empty;
    }
}
