using Microsoft.JSInterop;

namespace LibraryApp.Services;

public class AuthService
{
    private readonly IJSRuntime _js;
    private string? _token;
    private string? _username;
    private string? _role;

    public AuthService(IJSRuntime js) => _js = js;

    public string? Token => _token;
    public string? Username => _username;
    public string? Role => _role;
    public bool IsAuthenticated => !string.IsNullOrEmpty(_token);

    public async Task InitAsync()
    {
        try
        {
            _token    = await _js.InvokeAsync<string?>("localStorage.getItem", "lib_token");
            _username = await _js.InvokeAsync<string?>("localStorage.getItem", "lib_username");
            _role     = await _js.InvokeAsync<string?>("localStorage.getItem", "lib_role");
        }
        catch { /* JS недоступен при серверном рендеринге */ }
    }

    public async Task SetSessionAsync(string token, string username, string role)
    {
        _token    = token;
        _username = username;
        _role     = role;
        await _js.InvokeVoidAsync("localStorage.setItem", "lib_token",    token);
        await _js.InvokeVoidAsync("localStorage.setItem", "lib_username", username);
        await _js.InvokeVoidAsync("localStorage.setItem", "lib_role",     role);
    }

    public async Task LogoutAsync()
    {
        _token    = null;
        _username = null;
        _role     = null;
        await _js.InvokeVoidAsync("localStorage.removeItem", "lib_token");
        await _js.InvokeVoidAsync("localStorage.removeItem", "lib_username");
        await _js.InvokeVoidAsync("localStorage.removeItem", "lib_role");
    }
}
