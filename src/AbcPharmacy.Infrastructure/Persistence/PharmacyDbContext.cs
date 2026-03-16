using AbcPharmacy.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AbcPharmacy.Infrastructure.Persistence;

public sealed class PharmacyDbContext : DbContext
{
    public PharmacyDbContext(DbContextOptions<PharmacyDbContext> options)
        : base(options)
    {
    }

    public DbSet<Medicine> Medicines => Set<Medicine>();

    public DbSet<SaleRecord> SaleRecords => Set<SaleRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Medicine>(builder =>
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.FullName).HasMaxLength(200).IsRequired();
            builder.Property(x => x.Notes).HasMaxLength(1000);
            builder.Property(x => x.Brand).HasMaxLength(100).IsRequired();
            builder.Property(x => x.Price).HasPrecision(18, 2);
            builder.HasMany(x => x.SaleRecords)
                .WithOne()
                .HasForeignKey(x => x.MedicineId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<SaleRecord>(builder =>
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.UnitPrice).HasPrecision(18, 2);
            builder.Property(x => x.TotalAmount).HasPrecision(18, 2);
        });
    }
}
