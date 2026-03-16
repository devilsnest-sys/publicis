using AbcPharmacy.Application.DTOs;

namespace AbcPharmacy.Application.Interfaces;

public interface IMedicineService
{
    Task<IReadOnlyList<MedicineDto>> GetMedicinesAsync(string? searchTerm, CancellationToken cancellationToken);

    Task<MedicineDto> AddMedicineAsync(CreateMedicineDto request, CancellationToken cancellationToken);

    Task<SaleRecordDto> RecordSaleAsync(CreateSaleRecordDto request, CancellationToken cancellationToken);

    Task<IReadOnlyList<SaleRecordDto>> GetSaleRecordsAsync(CancellationToken cancellationToken);
}
