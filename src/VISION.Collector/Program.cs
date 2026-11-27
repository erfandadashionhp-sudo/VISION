using VISION.Collector;
using VISION.Infrastructure;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddVisionInfrastructure(
    builder.Configuration.GetConnectionString("VisionDatabase")
    ?? throw new InvalidOperationException("ConnectionStrings:VisionDatabase must be configured."));
builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();
