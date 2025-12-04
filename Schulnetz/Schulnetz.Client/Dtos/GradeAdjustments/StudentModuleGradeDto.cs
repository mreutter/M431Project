// Dtos/GradeAdjustments/StudentModuleGradeDto.cs
// Dieses DTO liefert die aktuelle Zeugnisnote eines Lernenden in einem bestimmten Modul.

namespace Schulnetz.Client.Dtos.GradeAdjustments
{
    public class StudentModuleGradeDto
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;

        public int ModuleId { get; set; }
        public string ModuleName { get; set; } = string.Empty;

        public double CurrentGrade { get; set; }   // Aktuelle Zeugnisnote, z. B. 4.5
    }
}
