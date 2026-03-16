namespace AbcPharmacy.Api.Contracts;

public sealed record CreateSaleRequest(
    Guid MedicineId,
    int QuantitySold,
    DateTime? SoldAtUtc);
