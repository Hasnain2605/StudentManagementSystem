namespace StudentManagementSystem.Models;

public class FeeRecord
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public Student? Student { get; set; }
    public decimal Amount { get; set; }
    public decimal PaidAmount { get; set; }
    public DateTime DueDate { get; set; } = DateTime.Today.AddMonths(1);
    public string Status { get; set; } = "Unpaid";
    public string? Description { get; set; }
}
