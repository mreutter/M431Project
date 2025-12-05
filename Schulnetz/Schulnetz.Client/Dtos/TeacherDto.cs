// Dtos/TeacherDto.cs
using System;

namespace Schulnetz.Client.Dtos
{
    /// <summary>
    /// Lehrperson.
    /// </summary>
    public class TeacherDto
    {
        public int Id { get; set; }
        public int VicePrincipalId { get; set; }
        public int SpecialisationId { get; set; }

        public string Firstname { get; set; } = string.Empty;
        public string Lastname { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }
}
