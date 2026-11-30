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
    public DbSet<AppUser> Users { get; set; }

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
        modelBuilder.Entity<AppUser>(entity =>
        {
            entity.HasKey(u => u.Id);

            entity.Property(u => u.Name)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(u => u.Email)
                .IsRequired()
                .HasMaxLength(150);

            entity.Property(u => u.NormalizedEmail)
                .IsRequired()
                .HasMaxLength(150);

            entity.HasIndex(u => u.NormalizedEmail)
                .IsUnique();

            entity.Property(u => u.PasswordHash)
                .IsRequired()
                .HasMaxLength(500);

            entity.Property(u => u.CreatedAt)
                .IsRequired();
        });

        modelBuilder.Entity<Employee>()
    .HasOne<AppUser>()
    .WithMany()
    .HasForeignKey(e => e.UserId)
    .OnDelete(DeleteBehavior.Restrict);

    }
}