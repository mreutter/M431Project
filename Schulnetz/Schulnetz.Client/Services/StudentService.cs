// Services/StudentService.cs
using System.Net.Http;
using Schulnetz.Client.Dtos;

namespace Schulnetz.Client.Services
{
    /// <summary>
    /// CRUD-Service für Lernende.
    /// </summary>
    public class StudentService : CrudServiceBase<StudentDto>
    {
        public StudentService(HttpClient httpClient)
            : base(httpClient, "api/students")
        {
        }
    }
}
