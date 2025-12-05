// Dtos/ExamDto.cs
using System;

namespace Schulnetz.Client.Dtos
{
    /// <summary>
    /// Prüfung innerhalb einer SubjectExecution.
    /// </summary>
    public class ExamDto
    {
        public int Id { get; set; }
        public int SubjectExecutionId { get; set; }
        public string Designation { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public double Weight { get; set; }
    }
}
