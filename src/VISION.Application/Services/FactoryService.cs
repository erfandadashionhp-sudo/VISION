using VISION.Application.Abstractions.Persistence;
using VISION.Application.Exceptions;
using VISION.Domain.Entities;

namespace VISION.Application.Services;

public sealed class FactoryService
{
    private readonly ICustomerRepository _customers;
    private readonly IFactoryRepository _factories;
    private readonly IUnitOfWork _unitOfWork;

    public FactoryService(
        ICustomerRepository customers,
        IFactoryRepository factories,
        IUnitOfWork unitOfWork)
    {
        _customers = customers;
        _factories = factories;
        _unitOfWork = unitOfWork;
    }

    public async Task<Factory> CreateAsync(
        Guid customerId,
        string name,
        string code,
        CancellationToken cancellationToken = default)
    {
        if (await _customers.GetByIdAsync(customerId, cancellationToken) is null)
        {
            throw new EntityNotFoundException(nameof(Customer), customerId);
        }

        var factory = new Factory(customerId, name, code);
        await _factories.AddAsync(factory, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return factory;
    }

    public async Task<Factory> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _factories.GetByIdAsync(id, cancellationToken)
            ?? throw new EntityNotFoundException(nameof(Factory), id);
    }

    public async Task<IReadOnlyList<Factory>> GetByCustomerIdAsync(
        Guid customerId,
        CancellationToken cancellationToken = default)
    {
        if (await _customers.GetByIdAsync(customerId, cancellationToken) is null)
        {
            throw new EntityNotFoundException(nameof(Customer), customerId);
        }

        return await _factories.GetByCustomerIdAsync(customerId, cancellationToken);
    }
}
