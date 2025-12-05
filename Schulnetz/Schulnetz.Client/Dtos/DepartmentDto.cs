// Dtos/DepartmentDto.cs
using System;

namespace Schulnetz.Client.Dtos
{
    /// <summary>
    /// Abteilung (z.B. Informatik, Gesundheit).
    /// </summary>
    public class DepartmentDto
    {
        public int Id { get; set; }
        public string Designation { get; set; } = string.Empty;
    }
}
