// Services/VicePrincipalService.cs
using System.Net.Http;
using Schulnetz.Client.Dtos;

namespace Schulnetz.Client.Services
{
    /// <summary>
    /// CRUD-Service für VicePrincipal (Abteilungsleitungen).
    /// Nutzt den generischen CrudServiceBase und spricht das Backend unter "api/viceprincipals" an.
    /// </summary>
    public class VicePrincipalService : CrudServiceBase<VicePrincipalDto>
    {
        /// <summary>
        /// Konstruktor, der den HttpClient übernimmt.
        /// </summary>
        /// <param name="httpClient">HttpClient, der auf die API zeigt.</param>
        public VicePrincipalService(HttpClient httpClient)
            : base(httpClient, "api/viceprincipals")
        {
        }
    }
}
