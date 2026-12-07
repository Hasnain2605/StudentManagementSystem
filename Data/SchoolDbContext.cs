using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Data;

public class SchoolDbContext(DbContextOptions<SchoolDbContext> options) : DbContext(options)
{
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<AttendanceRecord> AttendanceRecords => Set<AttendanceRecord>();
    public DbSet<FeeRecord> FeeRecords => Set<FeeRecord>();
    public DbSet<GradeRecord> GradeRecords => Set<GradeRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Student>().HasIndex(s => s.StudentNumber).IsUnique();
        modelBuilder.Entity<Student>().Property(s => s.FullName).HasMaxLength(150).IsRequired();
        modelBuilder.Entity<Course>().Property(c => c.Name).HasMaxLength(120).IsRequired();
        modelBuilder.Entity<AttendanceRecord>().HasOne(a => a.Student).WithMany().HasForeignKey(a => a.StudentId);
        modelBuilder.Entity<FeeRecord>().HasOne(f => f.Student).WithMany().HasForeignKey(f => f.StudentId);
        modelBuilder.Entity<GradeRecord>().HasOne(g => g.Student).WithMany().HasForeignKey(g => g.StudentId);
    }
}
