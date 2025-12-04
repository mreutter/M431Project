// Dtos/SpecialisationDto.cs
using System;

namespace Schulnetz.Client.Dtos
{
    /// <summary>
    /// Beruf / Fachrichtung.
    /// </summary>
    public class SpecialisationDto
    {
        public int Id { get; set; }
        public string Designation { get; set; } = string.Empty;
    }
}
