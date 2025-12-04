// Services/AuthService.cs
using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Schulnetz.Client.Dtos.Auth;

namespace Schulnetz.Client.Services
{
    /// <summary>
    /// Service für Authentication-Operationen:
    /// Login, 2FA-Überprüfung und Registrierung.
    /// </summary>
    public class AuthService
    {
        private readonly HttpClient _httpClient;

        /// <summary>
        /// Hier wird der HttpClient vom DI-Container eingespritzt.
        /// </summary>
        /// <param name="httpClient">HttpClient, der auf dein Backend zeigt.</param>
        public AuthService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        /// <summary>
        /// Sendet Email+Passwort an das Backend.
        /// Erwartet als Antwort ein LoginResponseDto.
        /// </summary>
        /// <param name="loginDto">Eingegebene Login-Daten.</param>
        public async Task<LoginResponseDto> LoginAsync(LoginDto loginDto)
        {
            HttpResponseMessage response =
                await _httpClient.PostAsJsonAsync("api/auth/login", loginDto);

            response.EnsureSuccessStatusCode();

            LoginResponseDto? result =
                await response.Content.ReadFromJsonAsync<LoginResponseDto>();

            if (result == null)
            {
                throw new InvalidOperationException("Login-Antwort war leer.");
            }

            return result;
        }

        /// <summary>
        /// Prüft den vom Benutzer eingegebenen 2FA-Code.
        /// Erwartet im Erfolgsfall ein Token.
        /// </summary>
        /// <param name="twoFaCodeDto">Eingegebener 2FA-Code.</param>
        public async Task<TwoFaResponseDto> VerifyTwoFaAsync(TwoFaCodeDto twoFaCodeDto)
        {
            HttpResponseMessage response =
                await _httpClient.PostAsJsonAsync("api/auth/verify-2fa", twoFaCodeDto);

            response.EnsureSuccessStatusCode();

            TwoFaResponseDto? result =
                await response.Content.ReadFromJsonAsync<TwoFaResponseDto>();

            if (result == null)
            {
                throw new InvalidOperationException("2FA-Antwort war leer.");
            }

            return result;
        }

        /// <summary>
        /// Schickt die Registrierung ans Backend.
        /// Normalerweise wird dort ein Bestätigungslink oder -Code gesendet.
        /// </summary>
        /// <param name="registerDto">Registrierungsdaten.</param>
        public async Task<RegisterResponseDto> RegisterAsync(RegisterDto registerDto)
        {
            HttpResponseMessage response =
                await _httpClient.PostAsJsonAsync("api/auth/register", registerDto);

            response.EnsureSuccessStatusCode();

            RegisterResponseDto? result =
                await response.Content.ReadFromJsonAsync<RegisterResponseDto>();

            if (result == null)
            {
                throw new InvalidOperationException("Register-Antwort war leer.");
            }

            return result;
        }
    }
}
