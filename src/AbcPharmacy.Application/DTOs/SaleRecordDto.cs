namespace AbcPharmacy.Application.DTOs;

public sealed record SaleRecordDto(
    Guid Id,
    Guid MedicineId,
    string MedicineName,
    string Brand,
    int QuantitySold,
    decimal UnitPrice,
    decimal TotalAmount,
    DateTime SoldAtUtc);
