namespace AbcPharmacy.Application.DTOs;

public sealed record MedicineDto(
    Guid Id,
    string FullName,
    string Notes,
    DateOnly ExpiryDate,
    int Quantity,
    decimal Price,
    string Brand,
    int DaysUntilExpiry,
    bool IsExpiringSoon,
    bool IsLowStock);
