using AbcPharmacy.Domain.Entities;

namespace AbcPharmacy.Domain.Repositories;

public interface IMedicineRepository
{
    Task<IReadOnlyList<Medicine>> GetAllAsync(CancellationToken cancellationToken);

    Task<Medicine?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task AddAsync(Medicine medicine, CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}
