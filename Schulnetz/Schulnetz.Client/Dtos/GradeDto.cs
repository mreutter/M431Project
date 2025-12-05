// Dtos/GradeDto.cs
using System;

namespace Schulnetz.Client.Dtos
{
    /// <summary>
    /// Note einer Prüfung für eine bestimmte Teilnahme.
    /// </summary>
    public class GradeDto
    {
        public int Id { get; set; }
        public int ExamId { get; set; }
        public int SubjectAttendanceId { get; set; }
        public double GradeValue { get; set; }
    }
}
