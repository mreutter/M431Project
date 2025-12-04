// Services/SubjectExecutionService.cs
using System.Net.Http;
using Schulnetz.Client.Dtos;

namespace Schulnetz.Client.Services
{
    /// <summary>
    /// CRUD-Service für SubjectExecutions (Durchführungen eines Faches).
    /// </summary>
    public class SubjectExecutionService : CrudServiceBase<SubjectExecutionDto>
    {
        public SubjectExecutionService(HttpClient httpClient)
            : base(httpClient, "api/subjectexecutions")
        {
        }
    }
}
