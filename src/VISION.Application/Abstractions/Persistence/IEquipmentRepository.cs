using VISION.Domain.Entities;

namespace VISION.Application.Abstractions.Persistence;

public interface IEquipmentRepository
{
    Task AddAsync(Equipment equipment, CancellationToken cancellationToken = default);
    Task<Equipment?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
