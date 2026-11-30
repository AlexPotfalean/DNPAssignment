using System.Text.Json;
using Entities;
using RepositoryContracts;

namespace FileRepositories;

public class UserFileRepository : IUserRepository
{
    private readonly string filePath = "users.json";
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    public UserFileRepository()
    {
        if (!File.Exists(filePath))
        {
            // Initial dummy data the first time the app runs
            List<User> seed = new()
            {
                new User("alice", "password1") { Id = 1 },
                new User("bob", "password2") { Id = 2 },
                new User("charlie", "password3") { Id = 3 }
            };
            File.WriteAllText(filePath, JsonSerializer.Serialize(seed, Options));
        }
    }

    public async Task<User> AddAsync(User user)
    {
        List<User> users = await LoadAsync();
        user.Id = users.Any() ? users.Max(u => u.Id) + 1 : 1;
        users.Add(user);
        await SaveAsync(users);
        return user;
    }

    public async Task UpdateAsync(User user)
    {
        List<User> users = await LoadAsync();
        User? existing = users.SingleOrDefault(u => u.Id == user.Id);
        if (existing is null)
        {
            throw new NotFoundException($"User with ID '{user.Id}' not found");
        }

        users.Remove(existing);
        users.Add(user);
        await SaveAsync(users);
    }

    public async Task DeleteAsync(int id)
    {
        List<User> users = await LoadAsync();
        User? existing = users.SingleOrDefault(u => u.Id == id);
        if (existing is null)
        {
            throw new NotFoundException($"User with ID '{id}' not found");
        }

        users.Remove(existing);
        await SaveAsync(users);
    }

    public async Task<User> GetSingleAsync(int id)
    {
        List<User> users = await LoadAsync();
        User? existing = users.SingleOrDefault(u => u.Id == id);
        if (existing is null)
        {
            throw new NotFoundException($"User with ID '{id}' not found");
        }

        return existing;
    }

    public IQueryable<User> GetMany()
    {
        // The interface is not async, so we have to use .Result here
        List<User> users = LoadAsync().Result;
        return users.AsQueryable();
    }

    private async Task<List<User>> LoadAsync()
    {
        string json = await File.ReadAllTextAsync(filePath);
        return JsonSerializer.Deserialize<List<User>>(json)!;
    }

    private async Task SaveAsync(List<User> users)
    {
        string json = JsonSerializer.Serialize(users, Options);
        await File.WriteAllTextAsync(filePath, json);
    }
}
