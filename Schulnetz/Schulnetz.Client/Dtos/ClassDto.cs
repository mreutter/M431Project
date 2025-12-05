// Dtos/ClassDto.cs
using System;

namespace Schulnetz.Client.Dtos
{
    /// <summary>
    /// Schulklasse (z.B. 1.108).
    /// </summary>
    public class ClassDto
    {
        public int Id { get; set; }
        public string Designation { get; set; } = string.Empty;
    }
}
