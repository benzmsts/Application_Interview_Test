using Microsoft.EntityFrameworkCore;
using WebApplication.Services.Models;

namespace WebApplication.Data
{
    public class InterviewTestDbContext : DbContext
    {
        public InterviewTestDbContext(DbContextOptions<InterviewTestDbContext> options) : base(options)
        {
        }

        public DbSet<Manufacturer> Manufacturers { get; set; }
        public DbSet<VehicleModel> VehicleModels { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Manufacturer>(entity =>
            {
                entity.ToTable("Manufacturer");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.ManufacturerName)
                    .IsRequired()
                    .HasMaxLength(200);
                entity.HasMany(e => e.VehicleModels)
                    .WithOne(p => p.Manufacturer)
                    .HasForeignKey(p => p.ManufacturerId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
            modelBuilder.Entity<VehicleModel>(entity =>
            {
                entity.ToTable("VehicleModel");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.ModelName)
                    .IsRequired()
                    .HasMaxLength(200);
                entity.Property(e => e.ManufacturerId)
                    .IsRequired();
            });
        }
    }
}