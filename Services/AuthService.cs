using Microsoft.Extensions.Configuration;
using Microsoft.Maui.Storage;
using System.Net.Http.Json;

public class AuthService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _config;
    public string? GetBaseUrl() => _config["ApiSettings:APIBaseUrl"];

    public AuthService(HttpClient httpClient, IConfiguration config)
    {
        _httpClient = httpClient;
        _config = config;
    }

    public async Task<bool> LoginAsync(string username, string password)
    {
        var response = await _httpClient.PostAsJsonAsync("auth/login", new { username, password });

        if (response.IsSuccessStatusCode)
        {
            var token = await response.Content.ReadAsStringAsync();
            await SecureStorage.SetAsync("auth_token", token);
            return true;
        }

        return false;
    }

    public async Task<string?> GetTokenAsync()
    {
        return await SecureStorage.GetAsync("auth_token");
    }

    public void Logout()
    {
        SecureStorage.Remove("auth_token");
    }
}
