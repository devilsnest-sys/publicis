namespace AbcPharmacy.Application.DTOs;

public sealed record CreateMedicineDto(
    string FullName,
    string Notes,
    DateOnly ExpiryDate,
    int Quantity,
    decimal Price,
    string Brand);
