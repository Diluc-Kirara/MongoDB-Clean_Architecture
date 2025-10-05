using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoComputer.Application.Interfaces;
using MongoComputer.Infrastructure.Persistence;
using MongoComputer.Infrastructure.Persistence.Repositories;

namespace MongoComputer.Infrastructure.Extensions;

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


        services.AddScoped<IComputerRepository, ComputerRepository>();


        return services;
    }
}
