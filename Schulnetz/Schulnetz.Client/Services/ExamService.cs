// Services/ExamService.cs
using System.Net.Http;
using Schulnetz.Client.Dtos;

namespace Schulnetz.Client.Services
{
    /// <summary>
    /// CRUD-Service für Prüfungen.
    /// </summary>
    public class ExamService : CrudServiceBase<ExamDto>
    {
        public ExamService(HttpClient httpClient)
            : base(httpClient, "api/exams")
        {
        }
    }
}
