using System.Net.Http.Headers;

namespace LibraryApp.Services;

public class TokenHandler : DelegatingHandler
{
    private readonly AuthService _auth;

    public TokenHandler(AuthService auth) => _auth = auth;

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request, CancellationToken cancellationToken)
    {
        if (!string.IsNullOrEmpty(_auth.Token))
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _auth.Token);

        return await base.SendAsync(request, cancellationToken);
    }
}
