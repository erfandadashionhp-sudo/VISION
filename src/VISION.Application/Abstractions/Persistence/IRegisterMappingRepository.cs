using VISION.Domain.Entities;

namespace VISION.Application.Abstractions.Persistence;

public interface IRegisterMappingRepository
{
    Task AddAsync(RegisterMapping mapping, CancellationToken cancellationToken = default);
    Task<RegisterMapping?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<RegisterMapping>> GetByProfileParameterIdAsync(
        Guid driveProfileParameterId,
        CancellationToken cancellationToken = default);
}
