public class GradeAdjustmentRequestDto
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public int ModuleId { get; set; }
    public double OldGrade { get; set; }
    public double NewGrade { get; set; }
    public string Comment { get; set; } = string.Empty;
    public int TeacherId { get; set; }
    public int VicePrincipalId { get; set; }
    public GradeAdjustmentStatus Status { get; set; }
}
hierarchische Mockup