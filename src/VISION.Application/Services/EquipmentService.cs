using VISION.Application.Abstractions.Persistence;
using VISION.Application.Exceptions;
using VISION.Domain.Entities;

namespace VISION.Application.Services;

public sealed class EquipmentService
{
    private readonly IFactoryRepository _factories;
    private readonly ILocationRepository _locations;
    private readonly IEquipmentRepository _equipment;
    private readonly IUnitOfWork _unitOfWork;

    public EquipmentService(
        IFactoryRepository factories,
        ILocationRepository locations,
        IEquipmentRepository equipment,
        IUnitOfWork unitOfWork)
    {
        _factories = factories;
        _locations = locations;
        _equipment = equipment;
        _unitOfWork = unitOfWork;
    }

    public async Task<Equipment> CreateAsync(
        Guid factoryId,
        Guid locationId,
        string name,
        string tag,
        string? description = null,
        CancellationToken cancellationToken = default)
    {
        await EnsureFactoryAndLocationAsync(factoryId, locationId, cancellationToken);

        var equipment = new Equipment(factoryId, locationId, name, tag, description);
        await _equipment.AddAsync(equipment, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return equipment;
    }

    public async Task<Equipment> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _equipment.GetByIdAsync(id, cancellationToken)
            ?? throw new EntityNotFoundException(nameof(Equipment), id);
    }

    public async Task UpdateAsync(
        Guid id,
        string name,
        string tag,
        string? description,
        Guid locationId,
        CancellationToken cancellationToken = default)
    {
        var equipment = await GetByIdAsync(id, cancellationToken);
        await EnsureFactoryAndLocationAsync(equipment.FactoryId, locationId, cancellationToken);

        equipment.Update(name, tag, description, locationId);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task MoveToLocationAsync(
        Guid id,
        Guid locationId,
        CancellationToken cancellationToken = default)
    {
        var equipment = await GetByIdAsync(id, cancellationToken);
        await EnsureFactoryAndLocationAsync(equipment.FactoryId, locationId, cancellationToken);

        equipment.Update(equipment.Name, equipment.Tag, equipment.Description, locationId);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task EnsureFactoryAndLocationAsync(
        Guid factoryId,
        Guid locationId,
        CancellationToken cancellationToken)
    {
        await FactoryLocationValidation.EnsureMatchesAsync(
            _factories,
            _locations,
            factoryId,
            locationId,
            "equipment",
            cancellationToken);
    }
}
