using Microsoft.Extensions.DependencyInjection;
using Twisto.CodeSample.DomainServices.Batches;

namespace Twisto.CodeSample.DomainServices;

public static class DependencyInjection
{
    public static IServiceCollection AddDomainServices(this IServiceCollection services)
    {
        return services
            .AddServices();
    }

    private static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddScoped<IBatchIngestorService, BatchIngestorService>();
        
        return services;
    }
}