// Services/SubjectAttendanceService.cs
using System.Net.Http;
using Schulnetz.Client.Dtos;

namespace Schulnetz.Client.Services
{
    /// <summary>
    /// CRUD-Service für SubjectAttendance (Teilnahmen).
    /// </summary>
    public class SubjectAttendanceService : CrudServiceBase<SubjectAttendanceDto>
    {
        public SubjectAttendanceService(HttpClient httpClient)
            : base(httpClient, "api/subjectattendances")
        {
        }
    }
}
