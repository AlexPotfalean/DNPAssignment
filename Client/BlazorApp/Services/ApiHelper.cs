using System.Net.Http.Json;

namespace BlazorApp.Services;

public static class ApiHelper
{
    // Throws an exception containing the server message if the call failed
    public static async Task ThrowIfFailedAsync(HttpResponseMessage response)
    {
        if (!response.IsSuccessStatusCode)
        {
            string message = await response.Content.ReadAsStringAsync();
            throw new Exception(string.IsNullOrWhiteSpace(message)
                ? $"Request failed with status {(int)response.StatusCode}"
                : message);
        }
    }

    public static async Task<T> ReadAsync<T>(HttpResponseMessage response)
    {
        await ThrowIfFailedAsync(response);
        T? result = await response.Content.ReadFromJsonAsync<T>();
        return result!;
    }
}
