using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace VISION.Infrastructure.Persistence;

public sealed class VisionDbContextFactory : IDesignTimeDbContextFactory<VisionDbContext>
{
    public VisionDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__VisionDatabase")
            ?? "Host=localhost;Port=5432;Database=vision;Username=vision_dev;Password=design_time_only";
        var options = new DbContextOptionsBuilder<VisionDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        return new VisionDbContext(options);
    }
}
