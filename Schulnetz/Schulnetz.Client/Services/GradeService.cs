// Services/GradeService.cs
using System.Net.Http;
using Schulnetz.Client.Dtos;

namespace Schulnetz.Client.Services
{
    /// <summary>
    /// CRUD-Service für Noten.
    /// </summary>
    public class GradeService : CrudServiceBase<GradeDto>
    {
        public GradeService(HttpClient httpClient)
            : base(httpClient, "api/grades")
        {
        }
    }
}
