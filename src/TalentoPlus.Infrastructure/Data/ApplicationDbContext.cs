using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TalentoPlus.Domain.Entities;
using TalentoPlus.Infrastructure.Identity;

namespace TalentoPlus.Infrastructure.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Employee> Employees { get; set; }
    public DbSet<Department> Departments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Employee configuration
        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.LastName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Position).IsRequired().HasMaxLength(150);
            entity.Property(e => e.Address).IsRequired().HasMaxLength(300);
            entity.Property(e => e.ProfessionalProfile).IsRequired().HasMaxLength(500);
            
            // Value Objects
            entity.OwnsOne(e => e.DocumentNumber, dn =>
            {
                dn.Property(d => d.Value)
                    .HasColumnName("DocumentNumber")
                    .IsRequired()
                    .HasMaxLength(20);
                dn.HasIndex(d => d.Value).IsUnique();
            });

            entity.OwnsOne(e => e.Email, em =>
            {
                em.Property(e => e.Value)
                    .HasColumnName("Email")
                    .IsRequired()
                    .HasMaxLength(100);
                em.HasIndex(e => e.Value).IsUnique();
            });

            entity.OwnsOne(e => e.Phone, ph =>
            {
                ph.Property(p => p.Value)
                    .HasColumnName("Phone")
                    .IsRequired()
                    .HasMaxLength(20);
            });

            entity.OwnsOne(e => e.Salary, sa =>
            {
                sa.Property(s => s.Amount)
                    .HasColumnName("Salary")
                    .IsRequired()
                    .HasColumnType("decimal(18,2)");
            });

            entity.HasOne(e => e.Department)
                .WithMany(d => d.Employees)
                .HasForeignKey(e => e.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Department configuration
        modelBuilder.Entity<Department>(entity =>
        {
            entity.HasKey(d => d.Id);
            entity.Property(d => d.Name).IsRequired().HasMaxLength(100);
            entity.HasIndex(d => d.Name).IsUnique();
        });

        // Seed departments
        modelBuilder.Entity<Department>().HasData(
            new { Id = 1, Name = "Logística" },
            new { Id = 2, Name = "Marketing" },
            new { Id = 3, Name = "Operaciones" },
            new { Id = 4, Name = "Recursos Humanos" },
            new { Id = 5, Name = "Tecnología" }
        );
    }
}
