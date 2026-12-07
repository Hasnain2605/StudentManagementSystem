using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.Models;

public class Student
{
    public int Id { get; set; }
    [Required, StringLength(20)] public string StudentNumber { get; set; } = "";
    [Required, StringLength(150)] public string FullName { get; set; } = "";
    [EmailAddress] public string? Email { get; set; }
    [Phone] public string? Phone { get; set; }
    public DateTime DateOfBirth { get; set; } = DateTime.Today.AddYears(-18);
    public string Gender { get; set; } = "Prefer not to say";
    public string? Address { get; set; }
    public string? Department { get; set; }
    public string? Semester { get; set; }
    public DateTime EnrollmentDate { get; set; } = DateTime.Today;
    public string Status { get; set; } = "Active";
}
