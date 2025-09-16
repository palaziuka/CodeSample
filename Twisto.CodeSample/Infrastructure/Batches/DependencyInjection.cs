using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Twisto.CodeSample.DomainServices.Batches;
using Twisto.CodeSample.Infrastructure.Batches.DbContext;
using Twisto.CodeSample.Infrastructure.Batches.Services;
using Twisto.CodeSample.Infrastructure.Batches.Services.Implementation;

namespace Twisto.CodeSample.Infrastructure.Batches;

internal static class DependencyInjection
{
    private const string ConnectionStringConfigValue = "DbConnectionString";

    public static IServiceCollection AddBatchesServices(this IServiceCollection services, IConfiguration config)
    {
        return services
            .AddDbContextServices(config)
            .AddBatchesServices();
    }
    
    private static IServiceCollection AddDbContextServices(this IServiceCollection services, IConfiguration config)
    {
        services.AddDbContextFactory<BatchDbContext>(
            options =>
            {
                options.UseSqlServer(config[ConnectionStringConfigValue],
                    sqlOptions => sqlOptions.EnableRetryOnFailure(
                        maxRetryCount: 5,
                        maxRetryDelay: TimeSpan.FromSeconds(30),
                        errorNumbersToAdd: null));
            }
        );
        
        return services;
    }
    
    private static IServiceCollection AddBatchesServices(this IServiceCollection services)
    {
        services.AddSingleton<IDbBatchesConverter, DbBatchesConverter>();
        services.AddScoped<IBatchesRepository, BatchesRepository>();
        
        return services;
    }
}