namespace StudentManagementSystem.Models;

public class AttendanceRecord
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public Student? Student { get; set; }
    public DateTime Date { get; set; } = DateTime.Today;
    public string Status { get; set; } = "Present";
    public string? CourseCode { get; set; }
}
