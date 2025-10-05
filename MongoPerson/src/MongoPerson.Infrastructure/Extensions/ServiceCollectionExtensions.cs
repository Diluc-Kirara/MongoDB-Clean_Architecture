using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoPerson.Application.Interfaces;
using MongoPerson.Infrastructure.Persistence;
using MongoPerson.Infrastructure.Persistence.Repositories;

namespace MongoPerson.Infrastructure.Extensions;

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


        services.AddScoped<IPersonRepository, PersonRepository>();


        return services;
    }
}
