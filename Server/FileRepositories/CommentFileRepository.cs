using System.Text.Json;
using Entities;
using RepositoryContracts;

namespace FileRepositories;

public class CommentFileRepository : ICommentRepository
{
    private readonly string filePath = "comments.json";
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    public CommentFileRepository()
    {
        if (!File.Exists(filePath))
        {
            List<Comment> seed = new()
            {
                new Comment("Thanks for having me!", 2, 1) { Id = 1 },
                new Comment("I like C#.", 1, 2) { Id = 2 },
                new Comment("Use LINQ more.", 3, 3) { Id = 3 }
            };
            File.WriteAllText(filePath, JsonSerializer.Serialize(seed, Options));
        }
    }

    public async Task<Comment> AddAsync(Comment comment)
    {
        List<Comment> comments = await LoadAsync();
        comment.Id = comments.Any() ? comments.Max(c => c.Id) + 1 : 1;
        comments.Add(comment);
        await SaveAsync(comments);
        return comment;
    }

    public async Task UpdateAsync(Comment comment)
    {
        List<Comment> comments = await LoadAsync();
        Comment? existing = comments.SingleOrDefault(c => c.Id == comment.Id);
        if (existing is null)
        {
            throw new NotFoundException($"Comment with ID '{comment.Id}' not found");
        }

        comments.Remove(existing);
        comments.Add(comment);
        await SaveAsync(comments);
    }

    public async Task DeleteAsync(int id)
    {
        List<Comment> comments = await LoadAsync();
        Comment? existing = comments.SingleOrDefault(c => c.Id == id);
        if (existing is null)
        {
            throw new NotFoundException($"Comment with ID '{id}' not found");
        }

        comments.Remove(existing);
        await SaveAsync(comments);
    }

    public async Task<Comment> GetSingleAsync(int id)
    {
        List<Comment> comments = await LoadAsync();
        Comment? existing = comments.SingleOrDefault(c => c.Id == id);
        if (existing is null)
        {
            throw new NotFoundException($"Comment with ID '{id}' not found");
        }

        return existing;
    }

    public IQueryable<Comment> GetMany()
    {
        List<Comment> comments = LoadAsync().Result;
        return comments.AsQueryable();
    }

    private async Task<List<Comment>> LoadAsync()
    {
        string json = await File.ReadAllTextAsync(filePath);
        return JsonSerializer.Deserialize<List<Comment>>(json)!;
    }

    private async Task SaveAsync(List<Comment> comments)
    {
        string json = JsonSerializer.Serialize(comments, Options);
        await File.WriteAllTextAsync(filePath, json);
    }
}
