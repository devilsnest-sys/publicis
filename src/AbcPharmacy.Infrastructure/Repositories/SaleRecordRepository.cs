using AbcPharmacy.Domain.Entities;
using AbcPharmacy.Domain.Repositories;
using AbcPharmacy.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AbcPharmacy.Infrastructure.Repositories;

public sealed class SaleRecordRepository : ISaleRecordRepository
{
    private readonly PharmacyDbContext _dbContext;

    public SaleRecordRepository(PharmacyDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<SaleRecord>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await _dbContext.SaleRecords
            .OrderByDescending(x => x.SoldAtUtc)
            .ToListAsync(cancellationToken);
    }
}
