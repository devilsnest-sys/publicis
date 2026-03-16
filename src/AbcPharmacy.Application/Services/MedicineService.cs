using AbcPharmacy.Application.DTOs;
using AbcPharmacy.Application.Interfaces;
using AbcPharmacy.Domain.Entities;
using AbcPharmacy.Domain.Repositories;

namespace AbcPharmacy.Application.Services;

public sealed class MedicineService : IMedicineService
{
    private readonly IMedicineRepository _medicineRepository;
    private readonly ISaleRecordRepository _saleRecordRepository;

    public MedicineService(IMedicineRepository medicineRepository, ISaleRecordRepository saleRecordRepository)
    {
        _medicineRepository = medicineRepository;
        _saleRecordRepository = saleRecordRepository;
    }

    public async Task<IReadOnlyList<MedicineDto>> GetMedicinesAsync(string? searchTerm, CancellationToken cancellationToken)
    {
        var medicines = await _medicineRepository.GetAllAsync(cancellationToken);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            medicines = medicines
                .Where(m => m.FullName.Contains(searchTerm.Trim(), StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        return medicines
            .OrderBy(m => m.FullName)
            .Select(MapMedicine)
            .ToList();
    }

    public async Task<MedicineDto> AddMedicineAsync(CreateMedicineDto request, CancellationToken cancellationToken)
    {
        var medicine = Medicine.Create(
            request.FullName,
            request.Notes,
            request.ExpiryDate,
            request.Quantity,
            request.Price,
            request.Brand);

        await _medicineRepository.AddAsync(medicine, cancellationToken);
        await _medicineRepository.SaveChangesAsync(cancellationToken);

        return MapMedicine(medicine);
    }

    public async Task<SaleRecordDto> RecordSaleAsync(CreateSaleRecordDto request, CancellationToken cancellationToken)
    {
        var medicine = await _medicineRepository.GetByIdAsync(request.MedicineId, cancellationToken)
            ?? throw new InvalidOperationException("Medicine not found.");

        var soldAtUtc = request.SoldAtUtc?.ToUniversalTime() ?? DateTime.UtcNow;
        var sale = medicine.RecordSale(request.QuantitySold, soldAtUtc);

        await _medicineRepository.SaveChangesAsync(cancellationToken);

        return MapSale(sale, medicine);
    }

    public async Task<IReadOnlyList<SaleRecordDto>> GetSaleRecordsAsync(CancellationToken cancellationToken)
    {
        var medicines = await _medicineRepository.GetAllAsync(cancellationToken);
        var medicineLookup = medicines.ToDictionary(m => m.Id);
        var saleRecords = await _saleRecordRepository.GetAllAsync(cancellationToken);

        return saleRecords
            .OrderByDescending(s => s.SoldAtUtc)
            .Select(s =>
            {
                var medicine = medicineLookup[s.MedicineId];
                return MapSale(s, medicine);
            })
            .ToList();
    }

    private static MedicineDto MapMedicine(Medicine medicine)
    {
        var daysUntilExpiry = medicine.ExpiryDate.DayNumber - DateOnly.FromDateTime(DateTime.UtcNow).DayNumber;

        return new MedicineDto(
            medicine.Id,
            medicine.FullName,
            medicine.Notes,
            medicine.ExpiryDate,
            medicine.Quantity,
            medicine.Price,
            medicine.Brand,
            daysUntilExpiry,
            daysUntilExpiry < 30,
            medicine.Quantity < 10);
    }

    private static SaleRecordDto MapSale(SaleRecord saleRecord, Medicine medicine)
    {
        return new SaleRecordDto(
            saleRecord.Id,
            saleRecord.MedicineId,
            medicine.FullName,
            medicine.Brand,
            saleRecord.QuantitySold,
            saleRecord.UnitPrice,
            saleRecord.TotalAmount,
            saleRecord.SoldAtUtc);
    }
}
