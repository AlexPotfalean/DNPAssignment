using Entities;
using RepositoryContracts;

namespace InMemoryRepositories;

public class CommentInMemoryRepository : ICommentRepository
{
    private readonly List<Comment> comments = new();

    public CommentInMemoryRepository()
    {
        // Dummy data (posts 1-3 and users 1-3 exist in the other repositories)
        comments.Add(new Comment("Thanks for having me!", 2, 1) { Id = 1 });
        comments.Add(new Comment("I like C#.", 1, 2) { Id = 2 });
        comments.Add(new Comment("Use LINQ more.", 3, 3) { Id = 3 });
    }

    public Task<Comment> AddAsync(Comment comment)
    {
        comment.Id = comments.Any() ? comments.Max(c => c.Id) + 1 : 1;
        comments.Add(comment);
        return Task.FromResult(comment);
    }

    public Task UpdateAsync(Comment comment)
    {
        Comment? existing = comments.SingleOrDefault(c => c.Id == comment.Id);
        if (existing is null)
        {
            throw new NotFoundException($"Comment with ID '{comment.Id}' not found");
        }

        comments.Remove(existing);
        comments.Add(comment);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(int id)
    {
        Comment? existing = comments.SingleOrDefault(c => c.Id == id);
        if (existing is null)
        {
            throw new NotFoundException($"Comment with ID '{id}' not found");
        }

        comments.Remove(existing);
        return Task.CompletedTask;
    }

    public Task<Comment> GetSingleAsync(int id)
    {
        Comment? existing = comments.SingleOrDefault(c => c.Id == id);
        if (existing is null)
        {
            throw new NotFoundException($"Comment with ID '{id}' not found");
        }

        return Task.FromResult(existing);
    }

    public IQueryable<Comment> GetMany()
    {
        return comments.AsQueryable();
    }
}
