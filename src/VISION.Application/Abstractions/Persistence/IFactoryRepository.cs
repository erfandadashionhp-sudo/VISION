using VISION.Domain.Entities;

namespace VISION.Application.Abstractions.Persistence;

public interface IFactoryRepository
{
    Task AddAsync(Factory factory, CancellationToken cancellationToken = default);
    Task<Factory?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Factory>> GetByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken = default);
}
