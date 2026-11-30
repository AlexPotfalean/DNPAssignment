using Entities;
using RepositoryContracts;

namespace InMemoryRepositories;

public class PostInMemoryRepository : IPostRepository
{
    private readonly List<Post> posts = new();

    public PostInMemoryRepository()
    {
        // Dummy data (users 1-3 exist in UserInMemoryRepository)
        posts.Add(new Post("Welcome", "Welcome to the forum!", 1) { Id = 1 });
        posts.Add(new Post("Favorite language?", "What is your favorite programming language?", 2) { Id = 2 });
        posts.Add(new Post("C# tips", "Share your best C# tips here.", 3) { Id = 3 });
    }

    public Task<Post> AddAsync(Post post)
    {
        post.Id = posts.Any() ? posts.Max(p => p.Id) + 1 : 1;
        posts.Add(post);
        return Task.FromResult(post);
    }

    public Task UpdateAsync(Post post)
    {
        Post? existing = posts.SingleOrDefault(p => p.Id == post.Id);
        if (existing is null)
        {
            throw new NotFoundException($"Post with ID '{post.Id}' not found");
        }

        posts.Remove(existing);
        posts.Add(post);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(int id)
    {
        Post? existing = posts.SingleOrDefault(p => p.Id == id);
        if (existing is null)
        {
            throw new NotFoundException($"Post with ID '{id}' not found");
        }

        posts.Remove(existing);
        return Task.CompletedTask;
    }

    public Task<Post> GetSingleAsync(int id)
    {
        Post? existing = posts.SingleOrDefault(p => p.Id == id);
        if (existing is null)
        {
            throw new NotFoundException($"Post with ID '{id}' not found");
        }

        return Task.FromResult(existing);
    }

    public IQueryable<Post> GetMany()
    {
        return posts.AsQueryable();
    }
}
