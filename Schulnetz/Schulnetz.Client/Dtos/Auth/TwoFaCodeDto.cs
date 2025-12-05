// Dtos/Auth/TwoFaCodeDto.cs
using System;

namespace Schulnetz.Client.Dtos.Auth
{
    /// <summary>
    /// Daten, die der Benutzer beim 2FA-Schritt eingibt.
    /// </summary>
    public class TwoFaCodeDto
    {
        /// <summary>
        /// Vom Benutzer eingegebener Code (z.B. 8-stellig).
        /// </summary>
        public string EnteredCode { get; set; } = string.Empty;

        /// <summary>
        /// E-Mail-Adresse, zu der der Code gehört.
        /// Damit das Backend den Benutzer zuordnen kann.
        /// </summary>
        public string Email { get; set; } = string.Empty;
    }
}
