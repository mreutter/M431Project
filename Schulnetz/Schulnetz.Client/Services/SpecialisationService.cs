// Services/SpecialisationService.cs
using System.Net.Http;
using Schulnetz.Client.Dtos;

namespace Schulnetz.Client.Services
{
    /// <summary>
    /// CRUD-Service für Specialisation (Berufe / Fachrichtungen).
    /// </summary>
    public class SpecialisationService : CrudServiceBase<SpecialisationDto>
    {
        /// <summary>
        /// Konstruktor, der den HttpClient übernimmt.
        /// </summary>
        /// <param name="httpClient">HttpClient, der auf die API zeigt.</param>
        public SpecialisationService(HttpClient httpClient)
            : base(httpClient, "api/specialisations")
        {
        }
    }
}
