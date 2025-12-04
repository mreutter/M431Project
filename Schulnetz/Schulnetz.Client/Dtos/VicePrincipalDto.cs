// Dtos/VicePrincipalDto.cs
using System;

namespace Schulnetz.Client.Dtos
{
    /// <summary>
    /// Abteilungsleiterin / Abteilungsleiter.
    /// </summary>
    public class VicePrincipalDto
    {
        public int Id { get; set; }
        public int DepartmentId { get; set; }
        public string Firstname { get; set; } = string.Empty;
        public string Lastname { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }
}
