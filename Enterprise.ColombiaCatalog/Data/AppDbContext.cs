using Microsoft.EntityFrameworkCore;
using Enterprise.ColombiaCatalog.Entities;

namespace Enterprise.ColombiaCatalog.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Region> Regions => Set<Region>();
    public DbSet<Department> Departments => Set<Department>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Region>(entity =>
        {
            entity.ToTable("Regions", "dbo");

            entity.HasKey(e => e.Id);

            entity.Property(e => e.Name)
                  .HasMaxLength(200)
                  .IsRequired();

            entity.Property(e => e.Description);

            entity.Property(e => e.SyncedAtUtc)
                  .IsRequired();
        });

        modelBuilder.Entity<Department>(entity =>
        {
            entity.ToTable("Departments", "dbo");

            entity.HasKey(d => d.Id);

            entity.Property(d => d.Name)
                .HasMaxLength(200)
                .IsRequired();

            entity.Property(d => d.Description).HasColumnName("Description");            

            entity.Property(d => d.SyncedAtUtc)
                .IsRequired();

            entity.HasOne(d => d.Region)
                .WithMany(r => r.Departments)
                .HasForeignKey(d => d.RegionId);
        });
    }



}