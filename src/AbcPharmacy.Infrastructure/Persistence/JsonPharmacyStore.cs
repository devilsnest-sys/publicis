using System.Text.Json;
using AbcPharmacy.Domain.Entities;
using AbcPharmacy.Infrastructure.Persistence.Models;
using Microsoft.EntityFrameworkCore;

namespace AbcPharmacy.Infrastructure.Persistence;

public sealed class JsonPharmacyStore
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true
    };

    private readonly string _filePath;

    public JsonPharmacyStore(string filePath)
    {
        _filePath = filePath;
    }

    public async Task SeedAsync(PharmacyDbContext dbContext, CancellationToken cancellationToken)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);

        if (await dbContext.Medicines.AnyAsync(cancellationToken))
        {
            return;
        }

        if (!File.Exists(_filePath))
        {
            var seedMedicines = GetSeedMedicines();
            dbContext.Medicines.AddRange(seedMedicines);
            await dbContext.SaveChangesAsync(cancellationToken);
            await PersistAsync(dbContext, cancellationToken);
            return;
        }

        await using var stream = File.OpenRead(_filePath);
        var snapshot = await JsonSerializer.DeserializeAsync<PharmacySnapshot>(stream, SerializerOptions, cancellationToken)
            ?? new PharmacySnapshot();

        foreach (var medicineSnapshot in snapshot.Medicines)
        {
            var sales = medicineSnapshot.SaleRecords
                .Select(s => SaleRecord.Rehydrate(s.Id, s.MedicineId, s.QuantitySold, s.UnitPrice, s.TotalAmount, s.SoldAtUtc))
                .ToList();

            var medicine = Medicine.Rehydrate(
                medicineSnapshot.Id,
                medicineSnapshot.FullName,
                medicineSnapshot.Notes,
                medicineSnapshot.ExpiryDate,
                medicineSnapshot.Quantity,
                medicineSnapshot.Price,
                medicineSnapshot.Brand,
                sales);

            dbContext.Medicines.Add(medicine);
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task PersistAsync(PharmacyDbContext dbContext, CancellationToken cancellationToken)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);

        var medicines = await dbContext.Medicines
            .Include(m => m.SaleRecords)
            .OrderBy(m => m.FullName)
            .ToListAsync(cancellationToken);

        var snapshot = new PharmacySnapshot
        {
            Medicines = medicines.Select(m => new MedicineSnapshot
            {
                Id = m.Id,
                FullName = m.FullName,
                Notes = m.Notes,
                ExpiryDate = m.ExpiryDate,
                Quantity = m.Quantity,
                Price = m.Price,
                Brand = m.Brand,
                SaleRecords = m.SaleRecords.Select(s => new SaleRecordSnapshot
                {
                    Id = s.Id,
                    MedicineId = s.MedicineId,
                    QuantitySold = s.QuantitySold,
                    UnitPrice = s.UnitPrice,
                    TotalAmount = s.TotalAmount,
                    SoldAtUtc = s.SoldAtUtc
                }).ToList()
            }).ToList()
        };

        await using var stream = File.Create(_filePath);
        await JsonSerializer.SerializeAsync(stream, snapshot, SerializerOptions, cancellationToken);
    }

    private static List<Medicine> GetSeedMedicines()
    {
        return
        [
            Medicine.Create("Amoxicillin 500mg", "Antibiotic capsules", DateOnly.FromDateTime(DateTime.UtcNow.AddDays(25)), 8, 12.50m, "PharmaCare"),
            Medicine.Create("Paracetamol 650mg", "Pain relief tablets", DateOnly.FromDateTime(DateTime.UtcNow.AddDays(140)), 45, 4.75m, "MediPlus"),
            Medicine.Create("Vitamin C 1000mg", "Immune support tablets", DateOnly.FromDateTime(DateTime.UtcNow.AddDays(300)), 18, 9.99m, "HealthFirst")
        ];
    }
}
