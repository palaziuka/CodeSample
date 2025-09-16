namespace Twisto.CodeSample.Infrastructure.TwistoApi.Services;

internal interface IAuthenticationService
{
    string GetBearerAuthString();
}