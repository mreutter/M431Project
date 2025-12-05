// Services/TeacherService.cs
using System.Net.Http;
using Schulnetz.Client.Dtos;

namespace Schulnetz.Client.Services
{
    /// <summary>
    /// CRUD-Service für Teacher (Lehrpersonen).
    /// </summary>
    public class TeacherService : CrudServiceBase<TeacherDto>
    {
        /// <summary>
        /// Konstruktor, der den HttpClient übernimmt.
        /// </summary>
        /// <param name="httpClient">HttpClient, der auf die API zeigt.</param>
        public TeacherService(HttpClient httpClient)
            : base(httpClient, "api/teachers")
        {
        }
    }
}
