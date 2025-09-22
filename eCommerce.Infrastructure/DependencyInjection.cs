
using eCommerce.Core.RepositoryContracts;
using eCommerce.Infrastructure.DbContexts;
using eCommerce.Infrastructure.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace eCommerce.Infrastructure;

public static class DependencyInjection
{
    /// <summary>
    /// Registers the dependencies defined in the Infrastructure layer of the application.
    /// </summary>
    /// <remarks>
    /// This method is intended to encapsulate all service registrations related to infrastructure concerns,
    /// such as database access, external services, caching, and other low-level operations.
    /// It should be called from the application's composition root (e.g., Program.cs).
    /// </remarks>
    /// <param name="services">
    /// The <see cref="IServiceCollection"/> instance to which the infrastructure services will be added.
    /// </param>
    /// <param name="configuration">
    /// The application configuration, which can be used to configure infrastructure services.
    /// </param>
    /// <returns>
    /// The same <see cref="IServiceCollection"/> instance, allowing for fluent chaining of service registrations.
    /// </returns>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddTransient<IUserRepository, UserRepository>();
    
        services.AddTransient<DapperDbContext>();
        Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;
    
        return services;
    }
}