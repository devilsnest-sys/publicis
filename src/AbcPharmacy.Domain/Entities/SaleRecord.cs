using AbcPharmacy.Domain.Common;

namespace AbcPharmacy.Domain.Entities;

public sealed class SaleRecord : Entity
{
    private SaleRecord()
    {
    }

    public Guid MedicineId { get; private set; }

    public int QuantitySold { get; private set; }

    public decimal UnitPrice { get; private set; }

    public decimal TotalAmount { get; private set; }

    public DateTime SoldAtUtc { get; private set; }

    internal static SaleRecord Create(Guid medicineId, int quantitySold, decimal unitPrice, DateTime soldAtUtc)
    {
        return new SaleRecord
        {
            Id = Guid.NewGuid(),
            MedicineId = medicineId,
            QuantitySold = quantitySold,
            UnitPrice = decimal.Round(unitPrice, 2, MidpointRounding.AwayFromZero),
            TotalAmount = decimal.Round(quantitySold * unitPrice, 2, MidpointRounding.AwayFromZero),
            SoldAtUtc = DateTime.SpecifyKind(soldAtUtc, DateTimeKind.Utc)
        };
    }

    public static SaleRecord Rehydrate(
        Guid id,
        Guid medicineId,
        int quantitySold,
        decimal unitPrice,
        decimal totalAmount,
        DateTime soldAtUtc)
    {
        return new SaleRecord
        {
            Id = id,
            MedicineId = medicineId,
            QuantitySold = quantitySold,
            UnitPrice = decimal.Round(unitPrice, 2, MidpointRounding.AwayFromZero),
            TotalAmount = decimal.Round(totalAmount, 2, MidpointRounding.AwayFromZero),
            SoldAtUtc = DateTime.SpecifyKind(soldAtUtc, DateTimeKind.Utc)
        };
    }
}
