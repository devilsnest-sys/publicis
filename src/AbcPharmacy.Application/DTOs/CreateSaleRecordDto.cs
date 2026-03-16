namespace AbcPharmacy.Application.DTOs;

public sealed record CreateSaleRecordDto(
    Guid MedicineId,
    int QuantitySold,
    DateTime? SoldAtUtc);
