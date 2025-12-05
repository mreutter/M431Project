// Dtos/SubjectAttendanceDto.cs
using System;

namespace Schulnetz.Client.Dtos
{
    /// <summary>
    /// Teilnahme eines Studenten an einer SubjectExecution.
    /// </summary>
    public class SubjectAttendanceDto
    {
        public int Id { get; set; }
        public int SubjectExecutionId { get; set; }
        public int StudentId { get; set; }
        public double? Average { get; set; }
    }
}
