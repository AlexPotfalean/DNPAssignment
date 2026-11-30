using Entities;
using RepositoryContracts;

namespace InMemoryRepositories;

public class UserInMemoryRepository : IUserRepository
{
    private readonly List<User> users = new();

    public UserInMemoryRepository()
    {
        // Dummy data
        users.Add(new User("alice", "password1") { Id = 1 });
        users.Add(new User("bob", "password2") { Id = 2 });
        users.Add(new User("charlie", "password3") { Id = 3 });
    }

    public Task<User> AddAsync(User user)
    {
        user.Id = users.Any() ? users.Max(u => u.Id) + 1 : 1;
        users.Add(user);
        return Task.FromResult(user);
    }

    public Task UpdateAsync(User user)
    {
        User? existing = users.SingleOrDefault(u => u.Id == user.Id);
        if (existing is null)
        {
            throw new NotFoundException($"User with ID '{user.Id}' not found");
        }

        users.Remove(existing);
        users.Add(user);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(int id)
    {
        User? existing = users.SingleOrDefault(u => u.Id == id);
        if (existing is null)
        {
            throw new NotFoundException($"User with ID '{id}' not found");
        }

        users.Remove(existing);
        return Task.CompletedTask;
    }

    public Task<User> GetSingleAsync(int id)
    {
        User? existing = users.SingleOrDefault(u => u.Id == id);
        if (existing is null)
        {
            throw new NotFoundException($"User with ID '{id}' not found");
        }

        return Task.FromResult(existing);
    }

    public IQueryable<User> GetMany()
    {
        return users.AsQueryable();
    }
}
