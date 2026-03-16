using AbcPharmacy.Domain.Entities;
using AbcPharmacy.Domain.Repositories;
using AbcPharmacy.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AbcPharmacy.Infrastructure.Repositories;

public sealed class MedicineRepository : IMedicineRepository
{
    private readonly PharmacyDbContext _dbContext;
    private readonly JsonPharmacyStore _jsonStore;

    public MedicineRepository(PharmacyDbContext dbContext, JsonPharmacyStore jsonStore)
    {
        _dbContext = dbContext;
        _jsonStore = jsonStore;
    }

    public async Task<IReadOnlyList<Medicine>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await _dbContext.Medicines
            .Include(m => m.SaleRecords)
            .OrderBy(m => m.FullName)
            .ToListAsync(cancellationToken);
    }

    public async Task<Medicine?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _dbContext.Medicines
            .Include(m => m.SaleRecords)
            .FirstOrDefaultAsync(m => m.Id == id, cancellationToken);
    }

    public Task AddAsync(Medicine medicine, CancellationToken cancellationToken)
    {
        return _dbContext.Medicines.AddAsync(medicine, cancellationToken).AsTask();
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        await _dbContext.SaveChangesAsync(cancellationToken);
        await _jsonStore.PersistAsync(_dbContext, cancellationToken);
    }
}
