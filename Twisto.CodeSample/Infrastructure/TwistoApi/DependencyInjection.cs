using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Twisto.CodeSample.Infrastructure.TwistoApi.Services;
using Twisto.CodeSample.Infrastructure.TwistoApi.Services.Implementation;

namespace Twisto.CodeSample.Infrastructure.TwistoApi;

internal static class DependencyInjection
{
    public static IServiceCollection AddTwistoServices(this IServiceCollection services, IConfiguration config)
    {
        services.AddSingleton<IAuthenticationService>(_ => new AuthenticationService(config["TwistoToken"] 
                                                                                     ?? throw new InvalidOperationException("Twisto Token is missing")));
        services.AddSingleton<IUrlBuilder, UrlBuilder>();
        
        services.AddScoped<ITwistoApiManager, TwistoApiManager>();
        
        return services;
    }
}