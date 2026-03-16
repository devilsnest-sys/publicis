using AbcPharmacy.Domain.Entities;

namespace AbcPharmacy.Domain.Repositories;

public interface ISaleRecordRepository
{
    Task<IReadOnlyList<SaleRecord>> GetAllAsync(CancellationToken cancellationToken);
}
