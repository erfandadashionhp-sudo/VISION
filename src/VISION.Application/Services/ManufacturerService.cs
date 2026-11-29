using VISION.Application.Abstractions.Persistence;
using VISION.Application.Exceptions;
using VISION.Domain.Entities;

namespace VISION.Application.Services;

public sealed class ManufacturerService
{
    private readonly IManufacturerRepository _manufacturers;
    private readonly IUnitOfWork _unitOfWork;

    public ManufacturerService(IManufacturerRepository manufacturers, IUnitOfWork unitOfWork)
    {
        _manufacturers = manufacturers;
        _unitOfWork = unitOfWork;
    }

    public async Task<Manufacturer> CreateAsync(
        string code,
        string name,
        CancellationToken cancellationToken = default)
    {
        var manufacturer = new Manufacturer(code, name);
        if (await _manufacturers.ExistsByCodeAsync(manufacturer.Code, cancellationToken: cancellationToken))
        {
            throw new InvalidBusinessOperationException($"Manufacturer code '{manufacturer.Code}' already exists.");
        }

        await _manufacturers.AddAsync(manufacturer, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return manufacturer;
    }

    public async Task<Manufacturer> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _manufacturers.GetByIdAsync(id, cancellationToken)
            ?? throw new EntityNotFoundException(nameof(Manufacturer), id);
    }

    public async Task UpdateAsync(
        Guid id,
        string code,
        string name,
        CancellationToken cancellationToken = default)
    {
        var manufacturer = await GetByIdAsync(id, cancellationToken);
        var candidate = new Manufacturer(id, code, name);
        if (await _manufacturers.ExistsByCodeAsync(candidate.Code, id, cancellationToken))
        {
            throw new InvalidBusinessOperationException($"Manufacturer code '{candidate.Code}' already exists.");
        }

        manufacturer.Update(candidate.Code, candidate.Name);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
