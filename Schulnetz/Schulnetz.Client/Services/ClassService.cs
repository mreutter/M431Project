// Services/ClassService.cs
using System.Net.Http;
using Schulnetz.Client.Dtos;

namespace Schulnetz.Client.Services
{
    /// <summary>
    /// CRUD-Service für Klassen.
    /// </summary>
    public class ClassService : CrudServiceBase<ClassDto>
    {
        public ClassService(HttpClient httpClient)
            : base(httpClient, "api/classes")
        {
        }
    }
}
