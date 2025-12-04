// Dtos/SubjectDto.cs
using System;

namespace Schulnetz.Client.Dtos
{
    /// <summary>
    /// Fach (z.B. M293).
    /// </summary>
    public class SubjectDto
    {
        public int Id { get; set; }
        public string Designation { get; set; } = string.Empty;
    }
}
