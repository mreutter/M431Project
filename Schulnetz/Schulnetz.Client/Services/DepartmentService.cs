// Services/DepartmentService.cs
using System.Net.Http;
using Schulnetz.Client.Dtos;

namespace Schulnetz.Client.Services
{
    /// <summary>
    /// CRUD-Service für Abteilungen.
    /// </summary>
    public class DepartmentService : CrudServiceBase<DepartmentDto>
    {
        public DepartmentService(HttpClient httpClient)
            : base(httpClient, "api/departments")
        {
        }
    }
}
