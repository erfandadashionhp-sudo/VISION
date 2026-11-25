using VISION.Application.Abstractions.Persistence;
using VISION.Application.Exceptions;
using VISION.Domain.Entities;

namespace VISION.Application.Services;

public sealed class LocationService
{
    private readonly IFactoryRepository _factories;
    private readonly ILocationRepository _locations;
    private readonly IUnitOfWork _unitOfWork;

    public LocationService(
        IFactoryRepository factories,
        ILocationRepository locations,
        IUnitOfWork unitOfWork)
    {
        _factories = factories;
        _locations = locations;
        _unitOfWork = unitOfWork;
    }

    public async Task<Location> CreateAsync(
        Guid factoryId,
        Guid? parentLocationId,
        string name,
        string code,
        CancellationToken cancellationToken = default)
    {
        if (await _factories.GetByIdAsync(factoryId, cancellationToken) is null)
        {
            throw new EntityNotFoundException(nameof(Factory), factoryId);
        }

        if (parentLocationId.HasValue)
        {
            var parent = await _locations.GetByIdAsync(parentLocationId.Value, cancellationToken)
                ?? throw new EntityNotFoundException(nameof(Location), parentLocationId.Value);

            if (parent.FactoryId != factoryId)
            {
                throw new InvalidReferenceException("The parent location must belong to the same factory.");
            }
        }

        var location = new Location(factoryId, parentLocationId, name, code);
        await _locations.AddAsync(location, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return location;
    }

    public async Task<Location> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _locations.GetByIdAsync(id, cancellationToken)
            ?? throw new EntityNotFoundException(nameof(Location), id);
    }
}
