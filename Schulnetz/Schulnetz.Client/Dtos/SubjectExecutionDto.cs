// Dtos/SubjectExecutionDto.cs
using System;

namespace Schulnetz.Client.Dtos
{
    /// <summary>
    /// Durchführung eines Fachs durch eine Lehrperson in einem Jahr.
    /// </summary>
    public class SubjectExecutionDto
    {
        public int Id { get; set; }
        public int TeacherId { get; set; }
        public int SubjectId { get; set; }
        public int Year { get; set; }
    }
}
