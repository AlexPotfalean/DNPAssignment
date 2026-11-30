using System.Net.Http.Json;
using ApiContracts;

namespace BlazorApp.Services;

public class HttpUserService : IUserService
{
    private readonly HttpClient client;

    public HttpUserService(HttpClient client)
    {
        this.client = client;
    }

    public async Task<UserDto> AddUserAsync(CreateUserDto request)
    {
        HttpResponseMessage response = await client.PostAsJsonAsync("users", request);
        return await ApiHelper.ReadAsync<UserDto>(response);
    }

    public async Task<UserDto> GetUserAsync(int id)
    {
        HttpResponseMessage response = await client.GetAsync($"users/{id}");
        return await ApiHelper.ReadAsync<UserDto>(response);
    }

    public async Task<List<UserDto>> GetUsersAsync(string? userNameContains = null)
    {
        string url = string.IsNullOrWhiteSpace(userNameContains)
            ? "users"
            : $"users?userNameContains={Uri.EscapeDataString(userNameContains)}";
        HttpResponseMessage response = await client.GetAsync(url);
        return await ApiHelper.ReadAsync<List<UserDto>>(response);
    }
}
