using Microsoft.EntityFrameworkCore;
using Samaritan.Api.Models;

namespace Samaritan.Api.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<QaEnvironment> QaEnvironments { get; set; } = null!;
    public DbSet<Database> Databases { get; set; } = null!;
    public DbSet<SharedDirectory> SharedDirectories { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<QaEnvironment>()
            .HasMany(e => e.Databases)
            .WithOne(d => d.QaEnvironment)
            .HasForeignKey(d => d.QaEnvironmentId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<QaEnvironment>()
            .HasMany(e => e.SharedDirectories)
            .WithOne(d => d.QaEnvironment)
            .HasForeignKey(d => d.QaEnvironmentId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}