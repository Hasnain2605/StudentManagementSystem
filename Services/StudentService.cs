using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Data;
using StudentManagementSystem.Models;

namespace StudentManagementSystem;

public class StudentService(IDbContextFactory<SchoolDbContext> factory)
{
    public async Task<List<Student>> SearchAsync(string? query = null)
    {
        await using var db = await factory.CreateDbContextAsync();
        var students = db.Students.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(query))
            students = students.Where(s => s.FullName.Contains(query) || s.StudentNumber.Contains(query)
                || (s.Email != null && s.Email.Contains(query)));
        return await students.OrderBy(s => s.FullName).ToListAsync();
    }

    public async Task SaveAsync(Student student)
    {
        await using var db = await factory.CreateDbContextAsync();
        if (student.Id == 0) db.Students.Add(student);
        else db.Students.Update(student);
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        await using var db = await factory.CreateDbContextAsync();
        var student = await db.Students.FindAsync(id);
        if (student is null) return;
        db.Students.Remove(student);
        await db.SaveChangesAsync();
    }

    public async Task<int> CountAsync()
    {
        await using var db = await factory.CreateDbContextAsync();
        return await db.Students.CountAsync();
    }
}
