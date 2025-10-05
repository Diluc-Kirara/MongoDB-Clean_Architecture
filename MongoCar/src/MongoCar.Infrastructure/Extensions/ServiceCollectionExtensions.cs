using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoCar.Application.Interfaces;
using MongoCar.Infrastructure.Persistence;
using MongoCar.Infrastructure.Persistence.Repositories;

namespace MongoCar.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var section = configuration.GetSection("MongoDb");
        var mongoSettings = new MongoDbSettings
        {
            ConnectionString = section["ConnectionString"]!,
            DatabaseName = section["DatabaseName"]!
        };


        services.AddSingleton(mongoSettings);
        services.AddSingleton<MongoDbContext>();


        services.AddScoped<ICarRepository, CarRepository>();


        return services;
    }
}
