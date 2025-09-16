namespace Twisto.CodeSample.Infrastructure.TwistoApi.Services.Implementation;

internal class AuthenticationService : IAuthenticationService
{
    private readonly string _token;

    public AuthenticationService(string token)
    {
        _token = token;
    }

    public string GetBearerAuthString()
    {
        return _token;
    }
}