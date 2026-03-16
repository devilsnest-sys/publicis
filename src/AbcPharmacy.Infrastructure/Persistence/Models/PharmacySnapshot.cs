namespace AbcPharmacy.Infrastructure.Persistence.Models;

public sealed class PharmacySnapshot
{
    public List<MedicineSnapshot> Medicines { get; set; } = [];
}

public sealed class MedicineSnapshot
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public DateOnly ExpiryDate { get; set; }
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    public string Brand { get; set; } = string.Empty;
    public List<SaleRecordSnapshot> SaleRecords { get; set; } = [];
}

public sealed class SaleRecordSnapshot
{
    public Guid Id { get; set; }
    public Guid MedicineId { get; set; }
    public int QuantitySold { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalAmount { get; set; }
    public DateTime SoldAtUtc { get; set; }
}
