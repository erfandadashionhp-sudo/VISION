using VISION.Application.Abstractions.Persistence;
using VISION.Application.Exceptions;
using VISION.Domain.Entities;

namespace VISION.Application.Services;

internal static class FactoryLocationValidation
{
    public static async Task EnsureMatchesAsync(
        IFactoryRepository factories,
        ILocationRepository locations,
        Guid factoryId,
        Guid locationId,
        string ownerName,
        CancellationToken cancellationToken)
    {
        if (await factories.GetByIdAsync(factoryId, cancellationToken) is null)
        {
            throw new EntityNotFoundException(nameof(Factory), factoryId);
        }

        var location = await locations.GetByIdAsync(locationId, cancellationToken)
            ?? throw new EntityNotFoundException(nameof(Location), locationId);

        if (location.FactoryId != factoryId)
        {
            throw new InvalidReferenceException($"The location must belong to the {ownerName}'s factory.");
        }
    }
}
