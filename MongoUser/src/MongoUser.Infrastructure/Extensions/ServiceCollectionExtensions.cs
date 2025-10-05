using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoUser.Application.Interfaces;
using MongoUser.Infrastructure.Persistence;
using MongoUser.Infrastructure.Persistence.Repositories;

namespace MongoUser.Infrastructure.Extensions;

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


        services.AddScoped<IUserRepository, UserRepository>();


        return services;
    }
}
