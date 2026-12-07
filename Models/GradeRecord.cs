namespace StudentManagementSystem.Models;

public class GradeRecord
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public Student? Student { get; set; }
    public string CourseCode { get; set; } = "";
    public decimal MarksObtained { get; set; }
    public decimal TotalMarks { get; set; } = 100;
    public string? Term { get; set; }
    public string LetterGrade => TotalMarks <= 0 ? "—" : (MarksObtained / TotalMarks) switch
    {
        >= .90m => "A+", >= .80m => "A", >= .70m => "B", >= .60m => "C", >= .50m => "D", _ => "F"
    };
}
