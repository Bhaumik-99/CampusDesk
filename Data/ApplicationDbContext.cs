using CampusDesk.Models;
using Microsoft.EntityFrameworkCore;

namespace CampusDesk.Data;

public sealed class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : DbContext(options)
{
    public DbSet<Student> Students => Set<Student>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasIndex(x => x.AdmissionNumber).IsUnique();
            entity.Property(x => x.AdmissionNumber).HasMaxLength(30).IsRequired();
            entity.Property(x => x.FirstName).HasMaxLength(80).IsRequired();
            entity.Property(x => x.LastName).HasMaxLength(80).IsRequired();
            entity.Property(x => x.Email).HasMaxLength(160);
            entity.Property(x => x.Course).HasMaxLength(100).IsRequired();
        });
    }
}
