using GymMembership.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace GymMembership.Data.Context
{
    /// <summary>
    /// Entity Framework Core database context for the Gym Membership system.
    /// </summary>
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Admins> Admins { get; set; } = null!;

        public DbSet<Members> Members { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Admins>(entity =>
            {
                entity.ToTable("Admins");

                entity.HasIndex(a => a.Username).IsUnique();
                entity.HasIndex(a => a.Email).IsUnique();

                entity.Property(a => a.Role).HasDefaultValue("Admin");
                entity.Property(a => a.IsActive).HasDefaultValue(true);
            });

            modelBuilder.Entity<Members>(entity =>
            {
                entity.ToTable("Members");

                entity.HasIndex(m => m.MemberCode);
                entity.HasIndex(m => m.Phone);

                entity.Property(m => m.Gender).HasDefaultValue("Male");
                entity.Property(m => m.Category).HasDefaultValue("Aerobics");
                entity.Property(m => m.MonthlyFee).HasPrecision(10, 2);
            });
        }
    }
}
