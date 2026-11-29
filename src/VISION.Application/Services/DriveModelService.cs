using VISION.Application.Abstractions.Persistence;
using VISION.Application.Exceptions;
using VISION.Domain.Entities;

namespace VISION.Application.Services;

public sealed class DriveModelService
{
    private readonly IManufacturerRepository _manufacturers;
    private readonly IDriveModelRepository _models;
    private readonly IUnitOfWork _unitOfWork;

    public DriveModelService(
        IManufacturerRepository manufacturers,
        IDriveModelRepository models,
        IUnitOfWork unitOfWork)
    {
        _manufacturers = manufacturers;
        _models = models;
        _unitOfWork = unitOfWork;
    }

    public async Task<DriveModel> CreateAsync(
        Guid manufacturerId,
        string code,
        string name,
        CancellationToken cancellationToken = default)
    {
        if (await _manufacturers.GetByIdAsync(manufacturerId, cancellationToken) is null)
        {
            throw new EntityNotFoundException(nameof(Manufacturer), manufacturerId);
        }

        var model = new DriveModel(manufacturerId, code, name);
        if (await _models.ExistsByManufacturerAndCodeAsync(
                manufacturerId,
                model.Code,
                cancellationToken: cancellationToken))
        {
            throw new InvalidBusinessOperationException(
                $"Drive model code '{model.Code}' already exists for this manufacturer.");
        }

        await _models.AddAsync(model, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return model;
    }

    public async Task<DriveModel> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _models.GetByIdAsync(id, cancellationToken)
            ?? throw new EntityNotFoundException(nameof(DriveModel), id);
    }

    public async Task UpdateAsync(
        Guid id,
        string code,
        string name,
        CancellationToken cancellationToken = default)
    {
        var model = await GetByIdAsync(id, cancellationToken);
        var candidate = new DriveModel(id, model.ManufacturerId, code, name);
        if (await _models.ExistsByManufacturerAndCodeAsync(
                model.ManufacturerId,
                candidate.Code,
                id,
                cancellationToken))
        {
            throw new InvalidBusinessOperationException(
                $"Drive model code '{candidate.Code}' already exists for this manufacturer.");
        }

        model.Update(candidate.Code, candidate.Name);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
