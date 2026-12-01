using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using VISION.Application.Abstractions.Persistence;
using VISION.Application.Services;
using VISION.Infrastructure.Persistence;

namespace VISION.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddVisionInfrastructure(
        this IServiceCollection services,
        string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

        services.AddDbContext<VisionDbContext>(options => options.UseNpgsql(connectionString));
        services.AddScoped<IUnitOfWork>(serviceProvider => serviceProvider.GetRequiredService<VisionDbContext>());
        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<IFactoryRepository, FactoryRepository>();
        services.AddScoped<ILocationRepository, LocationRepository>();
        services.AddScoped<IEquipmentRepository, EquipmentRepository>();
        services.AddScoped<IDeviceRepository, DeviceRepository>();
        services.AddScoped<IDeviceEquipmentLinkRepository, DeviceEquipmentLinkRepository>();
        services.AddScoped<IManufacturerRepository, ManufacturerRepository>();
        services.AddScoped<IDriveModelRepository, DriveModelRepository>();
        services.AddScoped<IParameterDefinitionRepository, ParameterDefinitionRepository>();
        services.AddScoped<IDriveProfileRepository, DriveProfileRepository>();
        services.AddScoped<IDriveProfileParameterRepository, DriveProfileParameterRepository>();
        services.AddScoped<IRegisterMappingRepository, RegisterMappingRepository>();
        services.AddScoped<CustomerService>();
        services.AddScoped<FactoryService>();
        services.AddScoped<LocationService>();
        services.AddScoped<EquipmentService>();
        services.AddScoped<DeviceService>();
        services.AddScoped<DeviceEquipmentLinkService>();

        return services;
    }
}
