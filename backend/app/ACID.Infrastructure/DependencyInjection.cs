using ACID.Application.Abstractions;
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

        return services;
    }
}