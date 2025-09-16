using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Twisto.CodeSample.Infrastructure.Batches;
using Twisto.CodeSample.Infrastructure.TwistoApi;

namespace Twisto.CodeSample.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration config)
    {
        return services
            .AddHttpClient()
            .AddBatchesServices(config)
            .AddTwistoServices(config);
    }
}