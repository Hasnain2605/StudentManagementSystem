using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.Models;

public class Course
{
    public int Id { get; set; }
    [Required, StringLength(120)] public string Name { get; set; } = "";
    [Required, StringLength(20)] public string Code { get; set; } = "";
    public int CreditHours { get; set; } = 3;
    public string? Department { get; set; }
    public string? Instructor { get; set; }
}
