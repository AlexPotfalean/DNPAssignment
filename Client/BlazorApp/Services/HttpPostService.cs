using System.Net.Http.Json;
using ApiContracts;

namespace BlazorApp.Services;

public class HttpPostService : IPostService
{
    private readonly HttpClient client;

    public HttpPostService(HttpClient client)
    {
        this.client = client;
    }

    public async Task<PostDto> AddPostAsync(CreatePostDto request)
    {
        HttpResponseMessage response = await client.PostAsJsonAsync("posts", request);
        return await ApiHelper.ReadAsync<PostDto>(response);
    }

    public async Task<PostDto> GetPostAsync(int id, bool includeAuthor = false, bool includeComments = false)
    {
        string url = $"posts/{id}?includeAuthor={includeAuthor.ToString().ToLower()}" +
                     $"&includeComments={includeComments.ToString().ToLower()}";
        HttpResponseMessage response = await client.GetAsync(url);
        return await ApiHelper.ReadAsync<PostDto>(response);
    }

    public async Task<List<PostDto>> GetPostsAsync()
    {
        HttpResponseMessage response = await client.GetAsync("posts");
        return await ApiHelper.ReadAsync<List<PostDto>>(response);
    }

    public async Task DeletePostAsync(int id)
    {
        HttpResponseMessage response = await client.DeleteAsync($"posts/{id}");
        await ApiHelper.ThrowIfFailedAsync(response);
    }
}
