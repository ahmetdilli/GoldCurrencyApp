using GoldCurrencyApp.API.Entities;
using Microsoft.EntityFrameworkCore;

namespace GoldCurrencyApp.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {

        }
        public DbSet<PriceHistory> PriceHistories => Set<PriceHistory>();

        protected override void OnModelCreating(
       ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<PriceHistory>(entity =>
            {
                entity.ToTable("PriceHistories");

                entity.HasKey(x => x.Id);

                entity.Property(x => x.Code)
                    .HasMaxLength(50)
                    .IsRequired();

                entity.Property(x => x.Name)
                    .HasMaxLength(150)
                    .IsRequired();

                entity.Property(x => x.Buy)
                    .HasPrecision(18, 4);

                entity.Property(x => x.Sell)
                    .HasPrecision(18, 4);

                entity.Property(x => x.Currency)
                    .HasMaxLength(10);

                entity.Property(x => x.Source)
                    .HasMaxLength(150);

                entity.HasIndex(x => new
                {
                    x.Code,
                    x.RecordedAt
                });
            });
        }
    }
}
