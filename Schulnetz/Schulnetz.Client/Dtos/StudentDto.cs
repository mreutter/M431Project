// Dtos/StudentDto.cs
using System;

namespace Schulnetz.Client.Dtos
{
    /// <summary>
    /// Lernende Person.
    /// </summary>
    public class StudentDto
    {
        public int Id { get; set; }
        public int ClassId { get; set; }
        public string Firstname { get; set; } = string.Empty;
        public string Lastname { get; set; } = string.Empty;
    }
}
