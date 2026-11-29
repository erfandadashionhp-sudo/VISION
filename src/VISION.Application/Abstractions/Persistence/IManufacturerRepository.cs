using VISION.Domain.Entities;

namespace VISION.Application.Abstractions.Persistence;

public interface IManufacturerRepository
{
    Task AddAsync(Manufacturer manufacturer, CancellationToken cancellationToken = default);
    Task<Manufacturer?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> ExistsByCodeAsync(
        string code,
        Guid? excludingId = null,
        CancellationToken cancellationToken = default);
}
