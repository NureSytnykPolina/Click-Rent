using Microsoft.EntityFrameworkCore;
using Click_Rent.Models;

namespace Click_Rent.Data
{
    public class RentDbContext : DbContext
    {
        public RentDbContext(DbContextOptions<RentDbContext> options)
            : base(options)
        {
        }

        public DbSet<Client> Clients { get; set; }
        public DbSet<WearType> Types { get; set; }
        public DbSet<Wear> Wears { get; set; }
        public DbSet<Rent> Rents { get; set; }
        public DbSet<Admin> Admins { get; set; }
        public DbSet<Measurement> Measurements { get; set; }

        // 🔹 Fluent API (ER-діаграма в коді)
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Clients
            modelBuilder.Entity<Client>(entity =>
            {
                entity.HasKey(c => c.client_id);

                entity.Property(c => c.name_surname)
                      .IsRequired()
                      .HasMaxLength(100);

                entity.Property(c => c.telephone)
                      .HasMaxLength(50);

                entity.Property(c => c.email)
                      .HasMaxLength(100);
            });

            // WearTypes
            modelBuilder.Entity<WearType>(entity =>
            {
                entity.HasKey(t => t.type_id);

                entity.Property(t => t.type_name)
                      .IsRequired()
                      .HasMaxLength(50);

                entity.Property(t => t.gender)
                      .HasMaxLength(20);
            });

            // Wears
            modelBuilder.Entity<Wear>(entity =>
            {
                entity.HasKey(w => w.wear_id);

                entity.Property(w => w.size)
                      .HasMaxLength(50);

                entity.Property(w => w.height)
                      .HasMaxLength(50);

                entity.HasOne<WearType>()
                      .WithMany()
                      .HasForeignKey(w => w.type_id)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Rents
            modelBuilder.Entity<Rent>(entity =>
            {
                entity.HasKey(r => r.rent_id);

                entity.HasOne<Client>()
                      .WithMany()
                      .HasForeignKey(r => r.client_id)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne<Wear>()
                      .WithMany()
                      .HasForeignKey(r => r.wear_id)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Admins
            modelBuilder.Entity<Admin>(entity =>
            {
                entity.HasKey(a => a.admin_id);

                entity.Property(a => a.admin_name)
                      .HasMaxLength(100);

                entity.Property(a => a.login)
                      .IsRequired()
                      .HasMaxLength(50);
            });
        }
    }
}
