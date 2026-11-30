using System.Text.Json;
using Entities;
using RepositoryContracts;

namespace FileRepositories;

public class PostFileRepository : IPostRepository
{
    private readonly string filePath = "posts.json";
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    public PostFileRepository()
    {
        if (!File.Exists(filePath))
        {
            List<Post> seed = new()
            {
                new Post("Welcome", "Welcome to the forum!", 1) { Id = 1 },
                new Post("Favorite language?", "What is your favorite programming language?", 2) { Id = 2 },
                new Post("C# tips", "Share your best C# tips here.", 3) { Id = 3 }
            };
            File.WriteAllText(filePath, JsonSerializer.Serialize(seed, Options));
        }
    }

    public async Task<Post> AddAsync(Post post)
    {
        List<Post> posts = await LoadAsync();
        post.Id = posts.Any() ? posts.Max(p => p.Id) + 1 : 1;
        posts.Add(post);
        await SaveAsync(posts);
        return post;
    }

    public async Task UpdateAsync(Post post)
    {
        List<Post> posts = await LoadAsync();
        Post? existing = posts.SingleOrDefault(p => p.Id == post.Id);
        if (existing is null)
        {
            throw new NotFoundException($"Post with ID '{post.Id}' not found");
        }

        posts.Remove(existing);
        posts.Add(post);
        await SaveAsync(posts);
    }

    public async Task DeleteAsync(int id)
    {
        List<Post> posts = await LoadAsync();
        Post? existing = posts.SingleOrDefault(p => p.Id == id);
        if (existing is null)
        {
            throw new NotFoundException($"Post with ID '{id}' not found");
        }

        posts.Remove(existing);
        await SaveAsync(posts);
    }

    public async Task<Post> GetSingleAsync(int id)
    {
        List<Post> posts = await LoadAsync();
        Post? existing = posts.SingleOrDefault(p => p.Id == id);
        if (existing is null)
        {
            throw new NotFoundException($"Post with ID '{id}' not found");
        }

        return existing;
    }

    public IQueryable<Post> GetMany()
    {
        List<Post> posts = LoadAsync().Result;
        return posts.AsQueryable();
    }

    private async Task<List<Post>> LoadAsync()
    {
        string json = await File.ReadAllTextAsync(filePath);
        return JsonSerializer.Deserialize<List<Post>>(json)!;
    }

    private async Task SaveAsync(List<Post> posts)
    {
        string json = JsonSerializer.Serialize(posts, Options);
        await File.WriteAllTextAsync(filePath, json);
    }
}
