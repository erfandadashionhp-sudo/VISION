using VISION.Application.Abstractions.Persistence;
using VISION.Application.Exceptions;
using VISION.Domain.Entities;

namespace VISION.Application.Services;

public sealed class FactoryService
{
    private readonly IFactoryRepository _factories;
    private readonly IUnitOfWork _unitOfWork;

    public FactoryService(IFactoryRepository factories, IUnitOfWork unitOfWork)
    {
        _factories = factories;
        _unitOfWork = unitOfWork;
    }

    public async Task<Factory> CreateAsync(string name, string code, CancellationToken cancellationToken = default)
    {
        var factory = new Factory(name, code);
        await _factories.AddAsync(factory, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return factory;
    }

    public async Task<Factory> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _factories.GetByIdAsync(id, cancellationToken)
            ?? throw new EntityNotFoundException(nameof(Factory), id);
    }
}
