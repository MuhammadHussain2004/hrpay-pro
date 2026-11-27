using Microsoft.EntityFrameworkCore;
using HRPayPro.Api.Models;

namespace HRPayPro.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(
        DbContextOptions<AppDbContext> options
    ) : base(options)
    {
    }

    public DbSet<Employee> Employees { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.Property(e => e.Name).HasMaxLength(100);

            entity.Property(e => e.Email).HasMaxLength(150);

            entity.Property(e => e.Department).HasMaxLength(100);

            entity.Property(e => e.Designation).HasMaxLength(100);

            entity.Property(e => e.Attendance).HasMaxLength(20);

            entity.Property(e => e.BasicSalary).HasPrecision(18, 2);

            entity.Property(e => e.Allowances).HasPrecision(18, 2);

            entity.Property(e => e.Deductions).HasPrecision(18, 2);
        });
    }
}