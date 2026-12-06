using ACID.Application.Abstractions;
using ACID.Infrastructure.Cti.Mock;
using ACID.Infrastructure.Storage.Mock;
using ACID.Infrastructure.Validation;
using Microsoft.Extensions.DependencyInjection;

namespace ACID.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<IContractValidator, ContractValidator>();

        // Mock storage. In T7 this line becomes: services.AddScoped<IEventStorage, DatabaseEventStorage>();
        services.AddSingleton<IEventStorage, InMemoryEventStorage>();
        services.AddSingleton<IDetectionStorage, InMemoryDetectionStorage>();
        services.AddSingleton<IIncidentStorage, FixtureIncidentStorage>();

        // Mock CTI client. In T10 this becomes an HTTP client for the CTI service.
        services.AddSingleton<ICtiClient, FixtureCtiClient>();

        return services;
    }
}